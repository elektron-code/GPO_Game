using UnityEngine.EventSystems;
using UnityEngine;

public class DropZone : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!InventoryCursor.Instance.HasItem()) return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            // ËÊÌ - בנמסאול גסו
            InventoryController.Instance.DropCursorItem();
            Debug.Log("Item is dropped!");
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            // ÏÊÌ - בנמסאול מהטם
            //InventoryController.Instance.DropSingleCursorItem();
        }
    }
}