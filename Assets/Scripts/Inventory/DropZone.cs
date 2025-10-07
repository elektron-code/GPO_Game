using UnityEngine.EventSystems;
using UnityEngine;

/// <summary>
/// Ловит клики вне инвентаря для выбрасывания предметов.
/// </summary>
public class DropZone : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!InventoryCursor.Instance.HasItem()) return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            // ЛКМ - бросаем все
            InventoryController.Instance.DropCursorItem();
            Debug.Log("Item is dropped!");
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            // ПКМ - бросаем один
            //InventoryController.Instance.DropSingleCursorItem();
        }
    }
}