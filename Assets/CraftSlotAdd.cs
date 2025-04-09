using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Слот для ингредиентов
/// </summary>
public class CraftSlotAdd : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        DraggableItem draggableItem = dropped.GetComponent<DraggableItem>();
        if (transform.childCount == 0 && draggableItem.item.type == ItemType.Ingredient)
        {
            draggableItem.parentAfterDrag = transform;
        }
        
    }

}
