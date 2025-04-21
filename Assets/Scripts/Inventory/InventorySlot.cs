using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlot : MonoBehaviour
{
    public Image slotImage; // Спрайт слота (фон)
    public Image itemImage; // Спрайт предмета
    public TextMeshProUGUI itemCountText; // Текст количества (если стакается)
    public int slotIndex; // Индекс слота в инвентаре

    /// <summary>
    /// Устанавливает в слот заданное количество предметов.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="amount"></param>
    public void SetItem(Item item, int amount)
    {
        if (item != null)
        {
            itemImage.sprite = Resources.Load<Sprite>(item.IconPath);
            itemImage.enabled = true;
            if (item.IsStackable && amount > 1)
            {
                itemCountText.text = amount.ToString();
                itemCountText.enabled = true;
            }
            else
            {
                itemCountText.enabled = false;
            }
        }
        else
        {
            itemImage.sprite = null;
            itemImage.enabled = false;
            itemCountText.enabled = false;
        }
    }

    /// <summary>
    /// Очищает слот.
    /// </summary>
    public void ClearSlot()
    {
        SetItem(null, 0);
    }
}