using UnityEngine;

public class WorldItem : MonoBehaviour
{
    public ItemData itemData;

    public void TryPickup()
    {
        bool added = InventorySystem.Instance.AddItem(itemData);

        if (added)
        {
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Инвентарь заполнен");
        }
    }
}