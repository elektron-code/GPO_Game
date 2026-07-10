using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using VContainer;

/// <summary>
/// Управляет отображением слотов инвентаря.
/// </summary>
public class InventorySlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Inject] private InventoryDragDropHandler _dragDropHandler;
    [Inject] private IInventoryCursor _inventoryCursor;
    [Inject] private ITooltipService _tooltip;
    [Inject] private IItemCatalog _itemCatalog;
    [Inject] private IInventory _inventory;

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

    private void OnDisable()
    {
        if (ItemImage.sprite != null && _originalScale != Vector2.zero)
            ItemImage.transform.localScale = _originalScale;
    }

    /// <summary>
    /// Устанавливает в слот заданное количество предметов.
    /// </summary>
    /// <param name="itemToSet"></param>
    /// <param name="amount"></param>
    public void SetItem(Item item, int amount)
    {
        if (item == null)
        {
            ClearSlot();
            return;
        }
        ItemImage.sprite = SpriteProvider.GetSprite(item.IconPath);
        ItemImage.enabled = true;
        // Если это зелье - настраиваем цвет жидкости
        if (item is Potion potion)
        {
            // Показываем жидкость и красим её в цвет зелья
            LiquidImage.enabled = true;
            LiquidImage.sprite = SpriteProvider.GetSprite("Sprites/Icons/Items/Potions/Liquid");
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
            if (!_inventoryCursor.HasItem())
            {
                string itemId = _inventory.GetItemId(SlotIndex);
                _tooltip.ShowTooltip(_itemCatalog.GetItem(itemId));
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
        if (ItemImage.sprite != null)
        {
            ItemImage.transform.localScale = _originalScale;

            _tooltip.HideTooltip();
        }
    }

    /// <summary>
    /// Обрабатывает клики по слоту.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerClick(PointerEventData eventData)
    {
        _dragDropHandler.HandleSlotClick(SlotIndex, eventData);
    }
}