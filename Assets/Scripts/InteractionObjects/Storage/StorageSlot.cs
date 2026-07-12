using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

/// <summary>
/// Визуальное представление слотов при открытом хранилище.
/// </summary>
public class StorageSlot : BaseSlot, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Inject] private ITooltipService _tooltip;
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

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_item != null)
        {
            _tooltip.ShowTooltip(_item);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _tooltip.HideTooltip();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _inputHandler.HandleSlotClick(SlotIndex, eventData, IsInventorySlot);
    }
}
