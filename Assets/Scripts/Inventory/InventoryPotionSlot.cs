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
    /// Ссылка на спрайт предмета.
    /// </summary>
    public Image ItemImage;

    [SerializeField] private int slotId;

    public PotionCraftController potionCraftController;

    /// <summary>
    /// Устанавливает в слот заданное количество предметов.
    /// </summary>
    public void SetItem(string itemId)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            ClearSlot();
        }

        potionCraftController.SelectIngredient(itemId, slotId);
        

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
        potionCraftController.DeleteIngredient(slotId);
        potionCraftController.UpdateCraft();
        ItemImage.sprite = null;
        ItemImage.enabled = false;
    }
}