using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Слот для зелий
/// </summary>
public class CraftSlotPotion : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        DraggableItem draggableItem = dropped.GetComponent<DraggableItem>();
        if (transform.childCount == 0 && draggableItem.item.type == ItemType.Potion)
        {
            draggableItem.parentAfterDrag = transform;
        }
        
    }

}
