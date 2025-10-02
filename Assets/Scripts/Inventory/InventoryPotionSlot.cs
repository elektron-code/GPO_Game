using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventoryPotionSlot : MonoBehaviour
{
    /// <summary>
    /// Исходный размер спрайта предмета в слоте.
    /// </summary>
    private Vector2 _originalScale; 

    /// <summary>
    /// Спрайт слота (фон).
    /// </summary>
    private Image _slotImage;

    /// <summary>
    /// Ссылка на спрайт предмета.
    /// </summary>
    public Image ItemImage; 

    /// <summary>
    /// Устанавливает в слот заданное количество предметов.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="amount"></param>
    public void SetItem(string itemId, int amount)
    {
        if (string.IsNullOrEmpty(itemId)) 
        {
            ClearSlot();
            return;
        }

        Item item = ItemController.Instance.GetItem(itemId); 
        if (item != null)
        {
            ItemImage.sprite = Resources.Load<Sprite>(item.IconPath);
            ItemImage.enabled = true;
        }
        else
        {
            Debug.LogError($"Item with ID {itemId} not found!");
            ClearSlot(); 
        }
    }

    /// <summary>
    /// Очищает слот.
    /// </summary>
    public void ClearSlot()
    {
        ItemImage.sprite = null;
        ItemImage.enabled = false;
    }

}