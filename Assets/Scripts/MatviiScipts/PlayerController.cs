using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float gravity = 9.81f;

    [Header("Footsteps")]
    public AudioSource footstepSource;
    public AudioClip floorSound;
    public AudioClip snowSound;
    public AudioClip mudSound;
    public AudioClip grassSound;
    public float stepInterval = 0.5f;

    private float stepTimer;
    private CharacterController controller;
    private float yVelocity; // ← добавили хранение вертикальной скорости

    private string currentSurface = "floor";
    public bool IsMoving { get; private set; }

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = transform.forward * v + transform.right * h;

        // ----- ПРАВИЛЬНАЯ ГРАВИТАЦИЯ -----
        if (controller.isGrounded)
        {
            if (yVelocity < 0)
                yVelocity = -2f; // слегка прижимаем к земле
        }
        else
        {
            yVelocity -= gravity * Time.deltaTime;
        }

        move.y = yVelocity;

        controller.Move(move * moveSpeed * Time.deltaTime);

        Vector3 horizontalMove = new Vector3(move.x, 0f, move.z);
        IsMoving = horizontalMove.magnitude > 0.1f && controller.isGrounded;

        HandleFootsteps();
    }

    void HandleFootsteps()
    {
        if (!IsMoving)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer += Time.deltaTime;

        if (stepTimer >= stepInterval)
        {
            PlayFootstep();
            stepTimer = 0f;
        }
    }

    void PlayFootstep()
    {
        AudioClip clip = floorSound;

        if (currentSurface == "snow") clip = snowSound;
        else if (currentSurface == "mud") clip = mudSound;
        else if (currentSurface == "grass") clip = grassSound;

        if (clip != null)
            footstepSource.PlayOneShot(clip);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.moveDirection.y < -0.3f)
        {
            currentSurface = hit.collider.tag;
        }
    }
}