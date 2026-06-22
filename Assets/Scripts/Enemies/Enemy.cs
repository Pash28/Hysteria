using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;
    public Animator animator;
    public Camera playerCamera;
    public MonoBehaviour playerMovement;
    public GameOverLoader gameOverLoader;

    [Header("Audio")]
    public AudioSource source;
    public AudioClip scream;
    public AudioClip walkSound;
    public AudioClip runSound;

    [Header("Settings")]
    public float walkDuration = 5f;
    public float walkSpeed = 3f;
    public float runSpeed = 8f;
    public float attackRange = 3.5f;

    private enum Phase { Walking, Running, Attacking, Dead }
    private Phase _phase = Phase.Walking;
    private float _timer = 0f;

    void OnEnable()
    {
        _phase = Phase.Walking;
        _timer = 0f;

        if (agent)
        {
            agent.enabled = true;
            agent.speed = walkSpeed;
            agent.isStopped = false;
        }

        animator.SetBool("IsAttacking", false);
        animator.SetFloat("Speed", 0f);

        if (source && scream)
            source.PlayOneShot(scream);

        PlayLoopSound(walkSound);
    }

    void Update()
    {
        if (_phase == Phase.Attacking || _phase == Phase.Dead) return;
        if (player == null) return;

        _timer += Time.deltaTime;

        if (_phase == Phase.Walking)
        {
            if (agent.enabled)
                agent.SetDestination(player.position);

            animator.SetFloat("Speed", agent.velocity.magnitude);

            if (_timer >= walkDuration)
                EnterRunPhase();

            return;
        }

        if (_phase == Phase.Running)
        {
            if (agent.enabled)
                agent.SetDestination(player.position);

            animator.SetFloat("Speed", agent.velocity.magnitude);

            float dist = Vector3.Distance(transform.position, player.position);
            
            Debug.Log($"Фаза: {_phase} | Дистанция: {dist:F2} | IsAttacking: {animator.GetBool("IsAttacking")} | Speed: {animator.GetFloat("Speed"):F2}");

            if (dist <= 150f)
                EnterAttackPhase();
        }
    }

    void EnterRunPhase()
    {
        _phase = Phase.Running;
        agent.speed = runSpeed;
        PlayLoopSound(runSound);
        Debug.Log("Враг перешёл в фазу бега");
    }

    void EnterAttackPhase()
    {
        _phase = Phase.Attacking;

        agent.ResetPath();
        agent.velocity = Vector3.zero;
        agent.isStopped = true;
        agent.enabled = false;

        if (playerMovement) playerMovement.enabled = false;
        if (source) source.Stop();

        
        if (source && scream)
            source.PlayOneShot(scream, 1f);

        
        UnityEngine.SceneManagement.SceneManager.LoadScene("attack");
    }

    float GetClipLength(string clipName)
    {
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName)
                return clip.length;
        }
        return 3.5f; 
    }

    void ForceLoad()
    {
        _phase = Phase.Dead;

        if (gameOverLoader != null)
            gameOverLoader.LoadGameOver();
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    void PlayLoopSound(AudioClip clip)
    {
        if (!source || !clip) return;
        source.Stop();
        source.clip = clip;
        source.loop = true;
        source.Play();
    }
}