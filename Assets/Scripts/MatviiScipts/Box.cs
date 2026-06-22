using UnityEngine;
using System.Collections;

public class DrawerSoundInteract : MonoBehaviour
{
    [Header("move")]
    public Vector3 moveOffset = new Vector3(0, 0, 2f);
    public float moveSpeed = 2f;

    [Header("sounds")]
    public AudioClip openSound;
    public AudioClip closeSound;

    [Header("cam")]
    public MonoBehaviour cameraLookScript; 

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool isMoving;
    private bool isOpen;
    private bool isPlayerNearby;

    private AudioSource audioSource;

    void Start()
    {
        startPos = transform.position;
        targetPos = startPos;
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                moveSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, targetPos) < 0.01f)
            {
                transform.position = targetPos;
                isMoving = false;
            }
        }

        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            ToggleDrawer();
        }
    }

    void ToggleDrawer()
    {
        if (isMoving) return;

        if (!isOpen)
        {
            targetPos = startPos + moveOffset;
            PlaySound(openSound);
            FreezeCamera(true);
        }
        else
        {
            targetPos = startPos;
            PlaySound(closeSound);
            FreezeCamera(false);
        }

        isOpen = !isOpen;
        isMoving = true;
    }

    void FreezeCamera(bool freeze)
    {
        if (cameraLookScript != null)
            cameraLookScript.enabled = !freeze;
    }

    void PlaySound(AudioClip clip)
    {
        if (clip == null) return;
        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            isPlayerNearby = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            isPlayerNearby = false;
    }
}