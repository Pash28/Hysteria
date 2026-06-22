using UnityEngine;

public class PickupDetector : MonoBehaviour
{
    private WorldItem currentItem;

    public GameObject pickupHint; 

    void Start()
    {
        pickupHint.SetActive(false); 
    }

    void Update()
    {
        if (currentItem != null)
        {
            pickupHint.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                bool added = InventorySystem.Instance.AddItem(currentItem.itemData);

                if (added)
                {
                    Destroy(currentItem.gameObject);
                    currentItem = null;
                    pickupHint.SetActive(false);
                }
            }
        }
        else
        {
            pickupHint.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pickup"))
        {
            currentItem = other.GetComponent<WorldItem>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Pickup"))
        {
            if (other.GetComponent<WorldItem>() == currentItem)
            {
                currentItem = null;
                pickupHint.SetActive(false);
            }
        }
    }
}