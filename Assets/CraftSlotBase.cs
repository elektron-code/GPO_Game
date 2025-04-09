using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Слот для базовых ингредиентов
/// </summary>
public class CraftSlotBase : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        DraggableItem draggableItem = dropped.GetComponent<DraggableItem>();
        if (transform.childCount == 0 && draggableItem.item.type == ItemType.BaseIngredient)
        {
            draggableItem.parentAfterDrag = transform;
        }
        
    }

}
