using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    /// <summary>
    /// Перетаскиваемое изображение (текущий предмет в слоте).
    /// </summary>
    private Image _image;

    /// <summary>
    /// Ссылка на InventoryController.
    /// </summary>
    private InventoryController _inventoryController;

    /// <summary>
    /// Индекс исходного слота.
    /// </summary>
    private int _sourceSlotIndex;

    /// <summary>
    /// ID предмета, который перетаскивается.
    /// </summary>
    private string _itemId; 

    /// <summary>
    /// Слот, в котором находится предмет.
    /// </summary>
    private InventorySlot _inventorySlot;

    /// <summary>
    /// Transform исходного слота.
    /// </summary>
    public Transform OriginalParent;

    /// <summary>
    /// Префаб предмета, который создаётся в мире при выбрасывании.
    /// </summary>
    public GameObject itemPrefab; 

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
        _sourceSlotIndex = slot.SlotIndex;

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
        bool droppedOnInventory = false;

        foreach (RaycastResult result in results)
        {
            GameObject hitObject = result.gameObject;

            InventorySlot slot = hitObject.GetComponent<InventorySlot>();
            if (slot != null)
            {
                destinationSlotIndex = slot.SlotIndex;
                droppedOnInventory = true;
                break;
            }

            //Проверяем по тегу, попал ли игрок на UI
            if (hitObject.CompareTag("MenuPage") || hitObject.CompareTag("MenuTab"))
            {
                droppedOnInventory = true;
            }
        }

        transform.SetParent(OriginalParent);
        transform.localPosition = Vector2.zero;

        if (droppedOnInventory)
        {
            //Если попал в слот
            if (destinationSlotIndex != -1)
            {
                _inventoryController.HandleItemDrop(_sourceSlotIndex, destinationSlotIndex);
            }
            //Если попал на UI
            else
            {
                _inventoryController.UpdateInventoryUI();
                Debug.Log("Мимо слота!");
            }
        }
        //Если попал за пределы инвентаря и UI
        else
        {
            ThrowItem();
            _inventoryController.RemoveItemFromInventorySlot(_sourceSlotIndex);
        }
        _inventorySlot.IsDragging = false;
    }

    /// <summary>
    /// Выбрасывает предмет из инвентаря и создаёт его в сцене.
    /// </summary>
    private void ThrowItem()
    {
        Transform playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (playerTransform != null)
        {
            InventorySlotData itemData = _inventoryController.Inventory.Slots[_sourceSlotIndex];
            GameObject droppedItemGO = Instantiate(itemPrefab, playerTransform.position, Quaternion.identity);
            WorldItem worldItem = droppedItemGO.GetComponent<WorldItem>();

            worldItem.SetItem(itemData.ItemId, itemData.Amount);

            Rigidbody2D rb = droppedItemGO.GetComponent<Rigidbody2D>();

            //Здесь задаём направление для выбрасывания предмета
            Vector3 throwDirection = (playerTransform.transform.forward + Vector3.right * 0.5f).normalized; 

            //Здесь придаём импульс предмету, чтобы он немного отлетел
            if (rb != null)
            {
                rb.AddForce(throwDirection * 5f, ForceMode2D.Impulse);
            }
            else
            {
                Debug.LogError("WorldItem prefab needs a Rigidbody2D component!");
            }
        }
        else
        {
            Debug.Log("Player tag is missing!");
        }
    }
}