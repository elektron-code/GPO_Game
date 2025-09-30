using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemDragHandler : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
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

    /// <summary>
    /// Флаг, указывающий, что предмет прикреплен к курсору
    /// </summary>
    private bool _isAttachedToCursor = false;

    /// <summary>
    /// Копия предмета, которая следует за курсором
    /// </summary>
    private GameObject _cursorItem;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void Start()
    {
        _inventoryController = FindAnyObjectByType<InventoryController>();
        _inventorySlot = GetComponentInParent<InventorySlot>();
    }

    private void Update()
    {
        // Если предмет прикреплен к курсору, обновляем его позицию
        if (_isAttachedToCursor && _cursorItem != null)
        {
            _cursorItem.transform.position = Input.mousePosition;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Первый клик - прикрепляем предмет к курсору
        if (!_isAttachedToCursor)
        {
            AttachItemToCursor();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Если предмет прикреплен к курсору и мы наводим на слот
        if (_isAttachedToCursor)
        {
            // Визуальная обратная связь - можно изменить цвет слота
            _image.color = new Color(0.8f, 0.8f, 1f, 0.7f);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Восстанавливаем нормальный цвет при уходе курсора
        _image.color = Color.white;
    }

    /// <summary>
    /// Прикрепляет предмет к курсору
    /// </summary>
    private void AttachItemToCursor()
    {
        _isAttachedToCursor = true;

        // Создаем копию предмета для курсора
        _cursorItem = Instantiate(gameObject, transform.root);
        _cursorItem.transform.SetAsLastSibling();

        // Убираем Raycast Target у оригинала, чтобы клики проходили сквозь него
        _image.raycastTarget = false;

        // Получаем компоненты у копии
        Image cursorImage = _cursorItem.GetComponent<Image>();
        ItemDragHandler cursorDragHandler = _cursorItem.GetComponent<ItemDragHandler>();

        // Отключаем функциональность перетаскивания у копии
        if (cursorDragHandler != null)
            cursorDragHandler.enabled = false;

        // Делаем копию полупрозрачной
        if (cursorImage != null)
            cursorImage.color = new Color(1f, 1f, 1f, 0.7f);

        // Запоминаем исходные данные
        OriginalParent = transform.parent;
        InventorySlot slot = OriginalParent.GetComponent<InventorySlot>();
        _sourceSlotIndex = slot.SlotIndex;
        _itemId = _inventoryController.Inventory.GetItemId(_sourceSlotIndex);

        _inventorySlot.IsDragging = true;

        // Подписываемся на клики по другим слотам
        StartCoroutine(WaitForDestinationClick());
    }

    private System.Collections.IEnumerator WaitForDestinationClick()
    {
        bool destinationSelected = false;

        while (!destinationSelected && _isAttachedToCursor)
        {
            if (Input.GetMouseButtonDown(0)) // Левый клик
            {
                List<RaycastResult> results = new List<RaycastResult>();
                PointerEventData pointerData = new PointerEventData(EventSystem.current)
                {
                    position = Input.mousePosition
                };
                EventSystem.current.RaycastAll(pointerData, results);

                int destinationSlotIndex = -1;

                foreach (RaycastResult result in results)
                {
                    GameObject hitObject = result.gameObject;

                    // Игнорируем сам предмет и его копию
                    if (hitObject == gameObject || hitObject == _cursorItem)
                        continue;

                    InventorySlot slot = hitObject.GetComponent<InventorySlot>();
                    if (slot != null)
                    {
                        destinationSlotIndex = slot.SlotIndex;
                        break;
                    }
                }

                if (destinationSlotIndex != -1)
                {
                    // Предмет помещен в другой слот
                    _inventoryController.HandleItemDrop(_sourceSlotIndex, destinationSlotIndex);
                    destinationSelected = true;
                }
                else
                {
                    // Проверяем, не кликнули ли за пределами инвентаря
                    bool clickedOnInventory = false;
                    foreach (RaycastResult result in results)
                    {
                        if (result.gameObject.CompareTag("MenuPage") ||
                            result.gameObject.CompareTag("MenuTab") ||
                            result.gameObject.GetComponent<InventorySlot>() != null)
                        {
                            clickedOnInventory = true;
                            break;
                        }
                    }

                    if (!clickedOnInventory)
                    {
                        // Выбрасываем предмет
                        ThrowItem();
                        _inventoryController.RemoveItemFromInventorySlot(_sourceSlotIndex);
                        destinationSelected = true;
                    }
                    else
                    {
                        // Кликнули по UI, но не по слоту - отмена перетаскивания
                        _inventoryController.UpdateInventoryUI();
                        Debug.Log("Мимо слота!");
                        destinationSelected = true;
                    }
                }
            }

            // Отмена перетаскивания по правой кнопке или ESC
            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                destinationSelected = true;
                _inventoryController.UpdateInventoryUI();
            }

            yield return null;
        }

        DetachItemFromCursor();
    }

    /// <summary>
    /// Открепляет предмет от курсора
    /// </summary>
    private void DetachItemFromCursor()
    {
        _isAttachedToCursor = false;

        // Восстанавливаем Raycast Target
        _image.raycastTarget = true;

        // Уничтожаем копию предмета
        if (_cursorItem != null)
        {
            Destroy(_cursorItem);
            _cursorItem = null;
        }

        _inventorySlot.IsDragging = false;

        // Обновляем отображение инвентаря
        _inventoryController.UpdateInventoryUI();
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