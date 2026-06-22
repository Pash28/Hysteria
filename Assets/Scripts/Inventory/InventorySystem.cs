using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance;

    public List<ItemData> items = new List<ItemData>();
    public int maxSlots = 3;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

   public bool AddItem(ItemData item)
{
    if (items.Count >= maxSlots)
        return false;

    items.Add(item);
    Debug.Log("Добавлен предмет: " + item.itemName);
    return true;
}
}