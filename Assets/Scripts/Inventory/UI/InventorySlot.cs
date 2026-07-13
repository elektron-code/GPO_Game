using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using VContainer;

/// <summary>
/// Управляет отображением слотов инвентаря.
/// </summary>
public class InventorySlot : BaseSlot, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Inject] private InventoryDragDropHandler _dragDropHandler;
    [Inject] private IInventoryCursor _inventoryCursor;
    [Inject] private ITooltipService _tooltip;

    public Image ItemImage => _itemImage;
    public TextMeshProUGUI ItemCountText => _countText;

    /// <summary>
    /// Исходный размер спрайта предмета в слоте.
    /// </summary>
    private Vector2 _originalScale;

    /// <summary>
    /// Коэффициент увеличения спрайта предмета при наведении.
    /// </summary>
    private float _scaleFactor = 1.1f;

    /// <summary>
    /// Индекс слота в инвентаре.
    /// </summary>
    public int SlotIndex;

    private void Start()
    {
        _originalScale = _itemImage.transform.localScale;
    }

    private void OnDisable()
    {
        if (_itemImage.sprite != null && _originalScale != Vector2.zero)
            _itemImage.transform.localScale = _originalScale;
    }

    /// <summary>
    /// Увеличивает размер изображения предмета при наведении курсора мыши на него.
    /// Показывает подсказку.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_itemImage.sprite != null)
        {
            if (!_inventoryCursor.HasItem())
            {
                _tooltip.ShowTooltip(_item);
            }
            _itemImage.transform.localScale = _originalScale * _scaleFactor;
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
        if (_itemImage.sprite != null)
        {
            _itemImage.transform.localScale = _originalScale;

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
        OnPointerEnter(eventData);
    }
}