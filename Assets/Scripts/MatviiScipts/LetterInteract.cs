using UnityEngine;

public class InteractOpenCanvas : MonoBehaviour
{
    public GameObject canvas;
    public GameObject hint;
    private bool playerInside = false;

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
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            canvas.SetActive(true);
            SetCursorState(true);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            hint.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            hint.SetActive(false);
            canvas.SetActive(false);
        }
    }
}