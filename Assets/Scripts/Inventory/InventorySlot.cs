using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image Icon; // Ссылка на Image, отображающий иконку предмета

    public int SlotIndex { get; set; }

    public Item CurrentItem { get; set; } // Ссылка на текущий Item

    public void SetItem(Item item)
    {
        CurrentItem = item;

        Icon.sprite = Resources.Load<Sprite>(CurrentItem.IconPath);
        Icon.enabled = true;
    }

    public void ClearSlot()
    {
        Icon.sprite = null;
        Icon.enabled = false; //Hide Icon
        CurrentItem = null;
    }
}