using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

/// <summary>
/// Управляет отображением слотов инвентаря.
/// </summary>
public class InventorySlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    /// <summary>
    /// Исходный размер спрайта предмета в слоте.
    /// </summary>
    private Vector2 _originalScale; 

    /// <summary>
    /// Коэффициент увеличения спрайта предмета при наведении.
    /// </summary>
    private float _scaleFactor = 1.1f; 

    /// <summary>
    /// Ссылка на спрайт предмета.
    /// </summary>
    public Image ItemImage;

    /// <summary>
    /// Ссылка на спрайт жидкости.
    /// Используется только для отображения зелий.
    /// </summary>
    public Image LiquidImage;

    /// <summary>
    /// Ссылка на текст количества предмета в слоте.
    /// </summary>
    public TextMeshProUGUI ItemCountText; // Текст количества (если стакается)

    /// <summary>
    /// Индекс слота в инвентаре.
    /// </summary>
    public int SlotIndex; 

    private void Start()
    {
        _originalScale = ItemImage.transform.localScale; 
    }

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
            // Если это зелье - настраиваем цвет жидкости
            if (item is Potion potion)
            {
                // Показываем жидкость и красим её в цвет зелья
                LiquidImage.enabled = true;
                LiquidImage.sprite = Resources.Load<Sprite>("Sprites/Icons/Items/Potions/Liquid");
                LiquidImage.color = potion.GetPotionColor;
            }
            else
            {
                // Для не-зелий (ингредиентов) прячем жидкость
                LiquidImage.enabled = false;
            }
            if (item.IsStackable && amount > 1)
            {
                ItemCountText.text = amount.ToString();
                ItemCountText.enabled = true;
            }
            else
            {
                ItemCountText.enabled = false;
            }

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
        ItemCountText.enabled = false;
        LiquidImage.enabled = false;
    }

    /// <summary>
    /// Увеличивает размер изображения предмета при наведении курсора мыши на него.
    /// Показывает подсказку.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (ItemImage.sprite != null)
        {
            if (!InventoryCursor.Instance.HasItem())
            {
                string itemId = InventoryController.Instance.GetItemIdFromSlot(SlotIndex);
                TooltipController.Instance.ShowTooltip(ItemController.Instance.GetItem(itemId));
            }
            ItemImage.transform.localScale = _originalScale * _scaleFactor;
        }
    }

    /// <summary>
    /// Возвращает размер изображения предмета к исходному значению 
    /// при покидании курсором мыши области предмета.
    /// Скрывает подсказку.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerExit(PointerEventData eventData)
    {
        if(ItemImage.sprite != null )
        {
            ItemImage.transform.localScale = _originalScale;

            TooltipController.Instance.HideTooltip();
        }
    }

    /// <summary>
    /// Обрабатывает клики по слоту.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerClick(PointerEventData eventData)
    {
        InventoryController.Instance.HandleSlotClick(SlotIndex, eventData);
    }
}