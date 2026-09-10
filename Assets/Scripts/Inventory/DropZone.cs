using UnityEngine.EventSystems;
using UnityEngine;
using VContainer;

/// <summary>
/// Ловит клики вне инвентаря для выбрасывания предметов.
/// </summary>
public class DropZone : MonoBehaviour, IPointerClickHandler
{
    [Inject] private ItemDropHandler _dropHandler;
    [Inject] private IInventoryCursor _cursorItem;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_cursorItem.HasItem()) return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            // ЛКМ - бросаем все
            _dropHandler.DropCursorItem();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            // ПКМ - бросаем один
            //InventoryController.Instance.DropSingleCursorItem();
        }
    }
}