using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform player;           // —ﬁƒ¿ œ≈–≈“¿Ÿ» Main Camera
    public Transform doorMesh;         // —ﬁƒ¿ œ≈–≈“¿Ÿ» Ã≈ÿ ƒ¬≈–»
    public float interactDistance = 2f;

    public float openAngle = 90f;
    public float speed = 3f;

    public AudioClip openSound;
    public AudioClip closeSound;

    private bool isOpen = false;
    private bool isMoving = false;

    private Quaternion closedRot;
    private Quaternion openRot;

    private AudioSource audioSource;

    void Start()
    {
       

        if (player == null)
            Debug.LogError(" PLAYER Õ≈ Õ¿«Õ¿◊≈Õ");

        if (doorMesh == null)
            Debug.LogError(" DOORMESH Õ≈ Õ¿«Õ¿◊≈Õ");

        closedRot = doorMesh.rotation;
        openRot = closedRot * Quaternion.Euler(0, 0, openAngle);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.Log(" AudioSource ‰Ó·‡‚ÎÂÌ ‡‚ÚÓÏ‡ÚË˜ÂÒÍË");
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
    }

    void Update()
    {
       

       

        if (player == null || doorMesh == null)
            return;

        float distance = Vector3.Distance(player.position, doorMesh.position);
       

        
        if (!isMoving && distance <= interactDistance && Input.GetKeyDown(KeyCode.E))
        {
          
            Toggle();
        }

        Quaternion targetRot = isOpen ? openRot : closedRot;

        doorMesh.rotation = Quaternion.RotateTowards(
            doorMesh.rotation,
            targetRot,
            speed * 100f * Time.deltaTime
        );

        if (Quaternion.Angle(doorMesh.rotation, targetRot) < 0.1f)
        {
            if (isMoving)
                Debug.Log(" ƒ¬≈–‹ «¿ ŒÕ◊»À¿ ƒ¬»∆≈Õ»≈");

            isMoving = false;
        }
    }

    void Toggle()
    {
        

        isOpen = !isOpen;
        isMoving = true;

        if (isOpen)
        {
            
            if (openSound != null)
                audioSource.PlayOneShot(openSound);
            else
                Debug.LogWarning(" openSound Õ≈ Õ¿«Õ¿◊≈Õ");
        }
        else
        {
            
            if (closeSound != null)
                audioSource.PlayOneShot(closeSound);
            else
                Debug.LogWarning(" closeSound Õ≈ Õ¿«Õ¿◊≈Õ");
        }
    }
}


