using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public Image[] slots;

    void Update()
    {
        Refresh();
    }

    void Refresh()
    {
        var items = InventorySystem.Instance.items;

        for (int i = 0; i < slots.Length; i++)
        {
            if (i < items.Count)
            {
                slots[i].sprite = items[i].icon;
                slots[i].enabled = true;
            }
            else
            {
                slots[i].enabled = false;
            }
        }
    }
}