using UnityEngine;

public class ChairInterrogation : MonoBehaviour
{
    public Camera chairCamera;
    public InterrogationNPC npc;

    private Camera playerCamera;
    private GameObject player;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip sitSound;
    public AudioClip standSound;

    

    private bool playerNearby = false;
    private bool sitting = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogError("Player not found!");
            return;
        }

        playerCamera = player.GetComponentInChildren<Camera>();

        if (playerCamera == null)
            Debug.LogError("Player camera not found!");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = false;
    }

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (!sitting)
                Sit();
            else
                StandUp();
        }
    }
    void SetCursorState(bool enabled)
    {
        Cursor.visible = enabled;

        if (enabled)
            Cursor.lockState = CursorLockMode.None;
        else
            Cursor.lockState = CursorLockMode.Locked;
    }

    void Sit()
    {
        
        if (npc == null || !npc.gameObject.activeInHierarchy)
        {
            Debug.Log("NPC не активен — диалог не запускается");
            return;
        }

        Debug.Log("Player sits on chair");

        if (playerCamera != null)
            playerCamera.enabled = false;

        if (chairCamera != null)
            chairCamera.enabled = true;

        SetCursorState(true);

        sitting = true;


        if (audioSource != null && sitSound != null)
            audioSource.PlayOneShot(sitSound);

        
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(npc.dialogue);
        }
        else
        {
            Debug.LogWarning("DialogueManager missing!");
        }
    }

    void StandUp()
    {
        Debug.Log("Player stands up");

        if (chairCamera != null)
            chairCamera.enabled = false;

        if (playerCamera != null)
            playerCamera.enabled = true;

        SetCursorState(false);

        sitting = false;

        if (audioSource != null && standSound != null)
            audioSource.PlayOneShot(standSound);

        
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.EndDialogue();
    }
}