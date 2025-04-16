using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;

    // Start is called before the first frame update
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent; //Save OG parent
        transform.SetParent(transform.root); //Above other canvas'
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position; //Follow the mouse
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true; //Enables raycasts

        InventorySlot dropSlot = eventData.pointerEnter?.GetComponent<InventorySlot>(); //Slot where item dropped
        if (dropSlot == null)
        {
            GameObject dropItem = eventData.pointerEnter;
            if (dropItem != null)
            {
                dropSlot = dropItem.GetComponentInParent<InventorySlot>();
            }
        }
        InventorySlot originalSlot = originalParent.GetComponent<InventorySlot>();

        if (dropSlot != null)
        {
            Item currentItem = originalSlot.CurrentItem;
            Item dropItem = dropSlot.CurrentItem;
            //Is a slot under drop point
            if (dropSlot.CurrentItem != null)
            {
                //Slot has an item - swap items
                dropSlot.Icon.transform.SetParent(originalSlot.transform);
                originalSlot.SetItem(currentItem);
                dropSlot.Icon.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }
            else
            {
                originalSlot.ClearSlot();
            }

            //Move item into drop slot
            transform.SetParent(dropSlot.transform);
            dropSlot.SetItem(currentItem);
        }
        else
        {
            //No slot under drop point
            transform.SetParent(originalParent);
        }

        GetComponent<RectTransform>().anchoredPosition = Vector2.zero; //Center
    }
}