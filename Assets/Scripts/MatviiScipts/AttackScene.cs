using System.Collections;
using UnityEngine;

public class AttackScenePlayer : MonoBehaviour
{
    public Animator animator;
    public AudioSource source;
    public AudioClip attackSound; 

    void Start()
    {
        if (source && attackSound)
            source.PlayOneShot(attackSound, 1f);

        animator.Play("Armature|Attack Baselayer", 0, 0f);

        StartCoroutine(WaitAndLoadGameOver());
    }

    IEnumerator WaitAndLoadGameOver()
    {
        yield return null;
        yield return null;

        while (true)
        {
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
            if (info.normalizedTime >= 0.95f)
                break;
            yield return null;
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
    }
}