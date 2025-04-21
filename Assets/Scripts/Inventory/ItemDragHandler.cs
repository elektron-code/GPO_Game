using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Transform originalParent;
    private Image _image;
    private InventoryController _inventoryController;
    private int _sourceSlotIndex; // Индекс слота, из которого начали перетаскивание

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void Start()
    {
        _inventoryController = FindAnyObjectByType<InventoryController>(); // Или FindFirstObjectByType, если уверен, что контроллер только один
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        _image.raycastTarget = false;
        _sourceSlotIndex = originalParent.GetComponent<InventorySlot>().slotIndex; // Запоминаем исходный индекс
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _image.raycastTarget = true;

        // Raycast, чтобы найти слот под курсором
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        int destinationSlotIndex = -1; // -1 означает, что не попали ни в один слот

        foreach (RaycastResult result in results)
        {
            InventorySlot slot = result.gameObject.GetComponent<InventorySlot>();
            if (slot != null)
            {
                destinationSlotIndex = slot.slotIndex;
                break; // Нашли слот, выходим
            }
        }

        transform.SetParent(originalParent);
        transform.localPosition = Vector3.zero;

        // Вызываем метод контроллера для перемещения предмета
        if (destinationSlotIndex != -1)
        {
            _inventoryController.HandleItemDrop(_sourceSlotIndex, destinationSlotIndex);
        }
        else
        {
            // Если не попали ни в один слот, возвращаем предмет на место
            _inventoryController.UpdateInventoryUI(); // Просто обновляем UI
        }
    }
}