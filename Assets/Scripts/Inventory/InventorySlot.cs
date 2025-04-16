using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{

    /// <summary>
    /// 
    /// </summary>
    public Image Icon; // Ссылка на Image, отображающий иконку предмета

    /// <summary>
    /// 
    /// </summary>
    public int SlotIndex { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public Item CurrentItem { get;  private set; } // Ссылка на текущий Item

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    public void SetItem(Item item)
    {
        CurrentItem = item;

        Icon.sprite = Resources.Load<Sprite>(CurrentItem.IconPath);
        Icon.enabled = true;
    }
    
}