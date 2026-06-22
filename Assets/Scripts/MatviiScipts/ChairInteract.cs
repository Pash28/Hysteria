using UnityEngine;
using System.Collections;

public class ChairInteract : MonoBehaviour
{
    public Camera chairCamera;

    private Camera playerCamera;
    public ChairUI chairUI;
    private MonoBehaviour playerCameraController;
    public GameObject QuestCanvas;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip sitSound;
    public AudioClip standSound;

    [Header("CanvasToHide")]
    public GameObject[] canvasToHide;

    private bool playerNearby;
    private bool sitting;
    private bool isSwitching = false;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        playerCamera = player.GetComponentInChildren<Camera>();
        playerCameraController = playerCamera.GetComponent<MonoBehaviour>();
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

    void SetCursorState(bool enabled)
    {
        Cursor.visible = enabled;

        if (enabled)
            Cursor.lockState = CursorLockMode.None;
        else
            Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (isSwitching) return;

        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (!sitting)
                Sit();
            else
                StandUp();
        }
    }

    void Sit()
    {
        StartCoroutine(SitRoutine());
    }

    void StandUp()
    {
        StartCoroutine(StandRoutine());
    }

    IEnumerator SitRoutine()
    {
        isSwitching = true;

        yield return null;

        if (playerCameraController != null)
            playerCameraController.enabled = false;

        playerCamera.tag = "Untagged";
        chairCamera.tag = "MainCamera";

        playerCamera.enabled = false;
        chairCamera.enabled = true;

        if (QuestCanvas != null)
            QuestCanvas.SetActive(true);

        sitting = true;
        SetCursorState(true);

        if (audioSource != null && sitSound != null)
            audioSource.PlayOneShot(sitSound);

        if (canvasToHide != null)
        {
            foreach (GameObject canvas in canvasToHide)
            {
                if (canvas != null)
                    canvas.SetActive(false);
            }
        }

        
        if (chairUI != null)
        {
            chairUI.StopAllCoroutines();
            chairUI.Hide();
            chairUI.Show();
        }

        yield return new WaitForEndOfFrame();

        isSwitching = false;
    }

    IEnumerator StandRoutine()
    {
        isSwitching = true;

        yield return null;

        chairCamera.enabled = false;
        playerCamera.enabled = true;

        chairCamera.tag = "Untagged";
        playerCamera.tag = "MainCamera";

        if (playerCameraController != null)
            playerCameraController.enabled = true;

        sitting = false;

        if (audioSource != null && standSound != null)
            audioSource.PlayOneShot(standSound);

        if (QuestCanvas != null)
            QuestCanvas.SetActive(false);

        if (chairUI != null)
        {
            chairUI.StopAllCoroutines();
            chairUI.Hide();
        }

        if (canvasToHide != null)
        {
            foreach (GameObject canvas in canvasToHide)
            {
                if (canvas != null)
                    canvas.SetActive(true);
            }
        }
        SetCursorState(false);

        yield return new WaitForEndOfFrame();

        isSwitching = false;
    }
}