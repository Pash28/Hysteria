using UnityEngine;

public class InteractHint : MonoBehaviour
{
    public GameObject hintText;
    public float interactRadius = 2f;

    private void Start()
    {
        hintText.SetActive(false);
    }

    private void Update()
    {
        bool nearInteractable = false;

        Collider[] hits = Physics.OverlapSphere(transform.position, interactRadius);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Interactable"))
            {
                nearInteractable = true;
                break;
            }
        }

        hintText.SetActive(nearInteractable);
    }
}
