using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Transform OriginalParent;
    private Image _image;
    private InventoryController _inventoryController;
    private int _sourceSlotIndex;
    private string _itemId; // ID предмета, который перетаскивается
    private InventorySlot _inventorySlot;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void Start()
    {
        _inventoryController = FindAnyObjectByType<InventoryController>();
        _inventorySlot = GetComponentInParent<InventorySlot>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        OriginalParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        _image.raycastTarget = false;
        InventorySlot slot = OriginalParent.GetComponent<InventorySlot>();
        _sourceSlotIndex = slot.slotIndex;

        // Получаем ID предмета из инвентаря
        _itemId = _inventoryController.Inventory.GetItemId(_sourceSlotIndex);

        _inventorySlot.IsDragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _image.raycastTarget = true;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        int destinationSlotIndex = -1;

        foreach (RaycastResult result in results)
        {
            InventorySlot slot = result.gameObject.GetComponent<InventorySlot>();
            if (slot != null)
            {
                destinationSlotIndex = slot.slotIndex;
                break;
            }
        }

        transform.SetParent(OriginalParent);
        transform.localPosition = Vector2.zero;

        if (destinationSlotIndex != -1)
        {
            _inventoryController.HandleItemDrop(_sourceSlotIndex, destinationSlotIndex);
        }
        else
        {
            _inventoryController.UpdateInventoryUI();
        }
        _inventorySlot.IsDragging = false;
    }
}