using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

/// <summary>
/// Визуальное представление слотов при открытом хранилище.
/// </summary>
public class StorageSlot : BaseSlot, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Inject] private ITooltipService _tooltip;
    [Inject] private IInventoryCursor _inventoryCursor;
    [Inject] private StorageInputHandler _inputHandler;

    private Vector2 _originalScale;
    private float _scaleFactor = 1.1f;

    public int SlotIndex { get; set; }
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// false - если это слот хранилища.
    /// true - если это слот инвентаря.
    /// </summary>
    public bool IsInventorySlot { get; private set; }

    private void Start()
    {
        _originalScale = _itemImage.transform.localScale;
    }

    /// <summary>
    /// Задаёт параметры слоту.
    /// </summary>
    /// <param name="slotIndex"></param>
    /// <param name="slotType">true - слот инвентаря, false - слот хранилища.</param>
    public void Configure(int slotIndex, bool slotType)
    {
        SlotIndex = slotIndex;
        IsInventorySlot = slotType;
    }

    public void SetActive(bool active)
    {
        IsActive = active;
        gameObject.SetActive(active);
        if (!active) ClearSlot();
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

    public void OnPointerClick(PointerEventData eventData)
    {
        _inputHandler.HandleSlotClick(SlotIndex, eventData, IsInventorySlot);
        OnPointerEnter(eventData);
    }
}
