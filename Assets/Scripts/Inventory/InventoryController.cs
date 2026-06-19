using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

public class InventoryController : MonoBehaviour
{
   /// <summary>
   /// Список слотов инвентаря (конкретно UI часть).
   /// Вся логика в Inventory.
   /// </summary>
    private List<InventorySlot> _slots = new List<InventorySlot>();

    /// <summary>
    /// Список слотов хотбара.
    /// </summary>
    private List<HotbarSlot> _hotbarSlots = new List<HotbarSlot>();

    /// <summary>
    /// Ссылка на инвентарь.
    /// </summary>
    private Inventory _inventory; 

    /// <summary>
    /// Ссылка на UI хотабара в инвентаре для размещения в нём слотов.
    /// </summary>
    public Transform InventoryHotBarPanel; 
    
    /// <summary>
    /// Ссылка на UI хотабара для размещения в нём слотов.
    /// </summary>
    public Transform HotBarPanel; 

    /// <summary>
    /// Ссылка на UI инвентаря для размещения в нём слотов.
    /// </summary>
    public Transform InventoryPanel;

    /// <summary>
    /// Префаб слота инвентаря.
    /// </summary>
    public GameObject InventorySlotPrefab; 
    
    /// <summary>
    /// Префаб слота хотбара.
    /// </summary>
    public GameObject HotbarSlotPrefab; 

    /// <summary>
    /// Размер инвентаря.
    /// </summary>
    public int InventorySize;

    /// <summary>
    /// Глобальная точка доступа к <see cref="InventoryController"/>.
    /// </summary>
    public static InventoryController Instance;

    /// <summary>
    /// Префаб для создания выброшенного из инвентаря объекта в мире.
    /// </summary>
    public GameObject ItemPrefab;

    /// <summary>
    /// Срабатывает при добавлении предмета в инвентарь.
    /// </summary>
    public Action<string, int> OnItemAdded;

    /// <summary>
    /// Срабатывает при выбрасывании предмета из инвентаря.
    /// </summary>
    public Action<string, int> OnItemDrop;

    [Inject] private IItemCatalog _itemCatalog;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject); // Сохраняем между сценами
        }
    }

    private void Start()
    {
        _inventory = new Inventory(InventorySize, _itemCatalog);
        CreateInventoryUI();

        // Для тестов
        AddItemToInventory("0001", 2000);
        AddItemToInventory("0001", 500);
        AddItemToInventory("0002", 100);
        AddItemToInventory("0003", 100);
        AddItemToInventory("0004", 1);
        AddItemToInventory("0004", 1);
        AddItemToInventory("tool_001", 1);
        AddItemToInventory("tool_002", 1);
        AddItemToInventory("food_001", 20); 
        AddItemToInventory("ingr_001", 20);
        AddItemToInventory("ingr_002", 20); 
        AddItemToInventory("ingr_003", 20); 
        AddItemToInventory("ingr_004", 20); 
        AddItemToInventory("ingr_005", 20); 
        AddItemToInventory("ingr_006", 20); 
        AddItemToInventory("ingr_007", 20); 
        AddItemToInventory("ingr_008", 20); 
        AddItemToInventory("ingr_009", 20); 
        AddItemToInventory("ingr_010", 20); 
        AddItemToInventory("ingr_011", 20); 
        AddItemToInventory("ingr_012", 20); 
    }

    /// <summary>
    /// Создает UI инвентаря, заполняя панели слотами.
    /// </summary>
    private void CreateInventoryUI()
    {
        for (int i = 0; i < InventorySize; i++)
        {
            Transform panel = (i < 10) ? InventoryHotBarPanel : InventoryPanel;

            GameObject slotGO = Instantiate(InventorySlotPrefab, panel);

            InventorySlot slot = slotGO.GetComponent<InventorySlot>();
            slot.SlotIndex = i;
            _slots.Add(slot);
        }
        for (int i = 0; i < 10 ; i++)
        {
            GameObject slotGO = Instantiate(HotbarSlotPrefab, HotBarPanel);

            HotbarSlot slot = slotGO.GetComponent<HotbarSlot>();
            slot.SlotIndex = i;
            slot.InventorySlot = _slots[i];
            slot.UpdateImage();

            _hotbarSlots.Add(slot);
        }
        HotbarController.Instance.HotbarSlots = _hotbarSlots;
        UpdateInventoryUI();
    }

    /// <summary>
    /// Полностью обновляет UI инвентаря (информацию о предметах) на основе текущих значений.
    /// </summary>
    public void UpdateInventoryUI()
    {
        for (int i = 0; i < InventorySize; i++)
        {
            string itemId = _inventory.Slots[i].ItemId;
            int amount = _inventory.Slots[i].Amount;

            // Передаем ID предмета и количество
            _slots[i].SetItem(itemId, amount);

            if (i < 10)
            {
                _hotbarSlots[i].UpdateImage();
            }
        }
    }

    /// <summary>
    /// Обновляет UI инвентаря на основе текущих значений в выбранном слоте.
    /// </summary>
    /// <param name="slotId">Id слота для обновления UI.</param>
    public void UpdateInventoryUI(int slotId)
    {
        //Обновляем информацию в первом слоте
        string itemId = _inventory.Slots[slotId].ItemId;
        int amount = _inventory.Slots[slotId].Amount;

        // Передаем ID предмета и количество
        _slots[slotId].SetItem(itemId, amount);

        if (slotId < 10)
        {
            _hotbarSlots[slotId].UpdateImage();
        }
    }

    /// <summary>
    /// Добавляет предмет в инвентарь в инвентарь.
    /// </summary>
    /// <param name="itemId">ID добавляемого предмета.</param>
    /// <param name="amount">Количество добавляемого предмета.</param>
    /// <returns>true если успешно, иначе false.</returns>
    public bool AddItemToInventory(string itemId, int amount = 1)
    {
        bool result = _inventory.AddItem(itemId, amount);
        UpdateInventoryUI();

        if (result) 
        {
            OnItemAdded?.Invoke(itemId, amount);

        }

return result;
    }

    /// <summary>
    /// Удаляет предмет из определённого слота инвентаря.
    /// </summary>
    /// <param name="slotId">ID слота из которого удаляем предмет.</param>
    /// <returns>true если успешно, иначе false.</returns>
    public bool RemoveItemFromInventorySlot(int slotId)
    {
        bool result = _inventory.RemoveItemAtSlot(slotId);
        UpdateInventoryUI(slotId);
        return result;
    }
    
    public bool RemoveItemFromInventorySlot(int slotId, int amount)
    {
        bool result = _inventory.RemoveItemAtSlot(slotId, amount);
        UpdateInventoryUI(slotId);
        return result;
    }

    /// <summary>
    /// Возвращает Id предмета из из заданного слота инвентаря.
    /// </summary>
    /// <param name="slotNumber"></param>
    /// <returns></returns>
    public string GetItemIdFromSlot(int slotNumber)
    {
        return _inventory.GetItemId(slotNumber);
    }

    /// <summary>
    /// Обрабатывает нажатие на слот инвентаря.
    /// </summary>
    /// <param name="slotIndex">Id нажатого слота.</param>
    /// <param name="eventData"></param>
    public void HandleSlotClick(int slotIndex, PointerEventData eventData)
    {
        bool hasCursorItem = InventoryCursor.Instance.HasItem();
        string cursorItemId = InventoryCursor.Instance.GetItemId();
        int cursorAmount = InventoryCursor.Instance.GetAmount();

        string slotItemId = _inventory.GetItemId(slotIndex);
        int slotAmount = _inventory.GetItemCount(slotIndex);

        if (eventData.button == PointerEventData.InputButton.Left) // ЛКМ
        {
            if (Input.GetKey(KeyCode.LeftShift)) // Shift + ЛКМ
            {
                HandleShiftLeftClick(slotIndex, hasCursorItem, cursorItemId,
                                   cursorAmount, slotItemId, slotAmount);
            }
            else // Обычный ЛКМ
            {
                HandleLeftClick(slotIndex, hasCursorItem, cursorItemId,
                              cursorAmount, slotItemId, slotAmount);
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right) // ПКМ
        {
            if (Input.GetKey(KeyCode.LeftShift)) // Shift + ПКМ
            {
                HandleShiftRightClick(slotIndex, hasCursorItem, cursorItemId,
                                    cursorAmount, slotItemId, slotAmount);
            }
            else if (Input.GetKey(KeyCode.LeftControl)) // Ctrl + ПКМ
            {
                HandleControlRightClick(slotIndex, hasCursorItem, cursorItemId,
                                      cursorAmount, slotItemId, slotAmount);
            }
            else // Обычный ПКМ
            {
                HandleRightClick(slotIndex, hasCursorItem, cursorItemId,
                               cursorAmount, slotItemId, slotAmount);
            }
        }
        _slots[slotIndex].OnPointerEnter(eventData);
    }

    /// <summary>
    /// Обрабатывает нажатие лкм.
    /// </summary>
    /// <param name="slotIndex">Id слота из которого берём предмет.</param>
    /// <param name="hasCursorItem">Флаг о наличии перетаскиваемого предмета.</param>
    /// <param name="cursorItemId">Id перетаскиваемого предмета.</param>
    /// <param name="cursorAmount">Количество перетаскиваемого предмета.</param>
    /// <param name="slotItemId">Id предмета в слоте.</param>
    /// <param name="slotAmount">Количество предметов в слоте.</param>
    private void HandleLeftClick(int slotIndex, bool hasCursorItem,
                               string cursorItemId, int cursorAmount,
                               string slotItemId, int slotAmount)
    {
        if (hasCursorItem)
        {
            // Есть предмет на курсоре
            if (string.IsNullOrEmpty(slotItemId))
            {
                // Слот пустой - кладем всю стопку
                _inventory.Slots[slotIndex].ItemId = cursorItemId;
                _inventory.Slots[slotIndex].Amount = cursorAmount;
                InventoryCursor.Instance.ClearCursor();
            }
            else if (slotItemId == cursorItemId)
            {
                // Тот же предмет - пытаемся добавить к существующей стопке
                Item item = ItemCatalog.Instance.GetItem(slotItemId);
                if (item != null && item.IsStackable)
                {
                    int spaceLeft = _inventory.MaxStackSize - slotAmount;
                    int amountToAdd = Mathf.Min(cursorAmount, spaceLeft);

                    _inventory.Slots[slotIndex].Amount += amountToAdd;

                    if (cursorAmount - amountToAdd > 0)
                    {
                        // Остаток остается на курсоре
                        InventoryCursor.Instance.SetCursorItem(cursorItemId, cursorAmount - amountToAdd);
                    }
                    else
                    {
                        InventoryCursor.Instance.ClearCursor();
                    }
                }
            }
            else
            {
                // Разные предметы - меняем местами
                string tempItemId = slotItemId;
                int tempAmount = slotAmount;

                _inventory.Slots[slotIndex].ItemId = cursorItemId;
                _inventory.Slots[slotIndex].Amount = cursorAmount;

                InventoryCursor.Instance.SetCursorItem(tempItemId, tempAmount);
            }
        }
        else
        {
            // Нет предмета на курсоре - берем всю стопку
            if (!string.IsNullOrEmpty(slotItemId))
            {
                InventoryCursor.Instance.SetCursorItem(slotItemId, slotAmount);
                _inventory.Slots[slotIndex].ItemId = null;
                _inventory.Slots[slotIndex].Amount = 0;
            }
        }

        UpdateInventoryUI(slotIndex);
    }

    /// <summary>
    /// Обрабатывает нажатие пкм.
    /// </summary>
    /// <param name="slotIndex">Id слота из которого берём предмет.</param>
    /// <param name="hasCursorItem">Флаг о наличии перетаскиваемого предмета.</param>
    /// <param name="cursorItemId">Id перетаскиваемого предмета.</param>
    /// <param name="cursorAmount">Количество перетаскиваемого предмета.</param>
    /// <param name="slotItemId">Id предмета в слоте.</param>
    /// <param name="slotAmount">Количество предметов в слоте.</param>
    private void HandleRightClick(int slotIndex, bool hasCursorItem,
                            string cursorItemId, int cursorAmount,
                            string slotItemId, int slotAmount)
    {
        if (hasCursorItem)
        {
            // Есть предмет на курсоре
            if (string.IsNullOrEmpty(slotItemId))
            {
                // Слот пустой - кладем один предмет
                _inventory.Slots[slotIndex].ItemId = cursorItemId;
                _inventory.Slots[slotIndex].Amount = 1;

                if (cursorAmount - 1 > 0)
                {
                    InventoryCursor.Instance.SetCursorItem(cursorItemId, cursorAmount - 1);
                }
                else
                {
                    InventoryCursor.Instance.ClearCursor();
                }
            }
            else if (slotItemId == cursorItemId)
            {
                // Тот же предмет - добавляем один к стопке
                Item item = ItemCatalog.Instance.GetItem(slotItemId);
                if (item != null && item.IsStackable && slotAmount < _inventory.MaxStackSize)
                {
                    _inventory.Slots[slotIndex].Amount += 1;

                    if (cursorAmount - 1 > 0)
                    {
                        InventoryCursor.Instance.SetCursorItem(cursorItemId, cursorAmount - 1);
                    }
                    else
                    {
                        InventoryCursor.Instance.ClearCursor();
                    }
                }
            }
            // Если разные предметы - ничего не делаем
        }
        else
        {
            // Нет предмета на курсоре - берем ОДИН предмет из стопки
            if (!string.IsNullOrEmpty(slotItemId))
            {
                if (slotAmount > 1)
                {
                    // Если в стопке больше одного предмета - берем один, остальное оставляем
                    InventoryCursor.Instance.SetCursorItem(slotItemId, 1);
                    _inventory.Slots[slotIndex].Amount = slotAmount - 1;
                }
                else
                {
                    // Если в стопке только один предмет - берем весь
                    InventoryCursor.Instance.SetCursorItem(slotItemId, 1);
                    _inventory.Slots[slotIndex].ItemId = null;
                    _inventory.Slots[slotIndex].Amount = 0;
                }
            }
        }

        UpdateInventoryUI(slotIndex);
    }

    /// <summary>
    /// Обрабатывает нажатие shift + лкм.
    /// </summary>
    /// <param name="slotIndex">Id слота из которого берём предмет.</param>
    /// <param name="hasCursorItem">Флаг о наличии перетаскиваемого предмета.</param>
    /// <param name="cursorItemId">Id перетаскиваемого предмета.</param>
    /// <param name="cursorAmount">Количество перетаскиваемого предмета.</param>
    /// <param name="slotItemId">Id предмета в слоте.</param>
    /// <param name="slotAmount">Количество предметов в слоте.</param>
    private void HandleShiftLeftClick(int slotIndex, bool hasCursorItem,
                                    string cursorItemId, int cursorAmount,
                                    string slotItemId, int slotAmount)
    {
        // Shift+ЛКМ - быстрая переброска между инвентарем и хотбаром (первые 10 слотов)
        // Реализовать по необходимости
    }

    /// <summary>
    /// Обрабатывает нажатие shift + пкм.
    /// </summary>
    /// <param name="slotIndex">Id слота из которого берём предмет.</param>
    /// <param name="hasCursorItem">Флаг о наличии перетаскиваемого предмета.</param>
    /// <param name="cursorItemId">Id перетаскиваемого предмета.</param>
    /// <param name="cursorAmount">Количество перетаскиваемого предмета.</param>
    /// <param name="slotItemId">Id предмета в слоте.</param>
    /// <param name="slotAmount">Количество предметов в слоте.</param>
    private void HandleShiftRightClick(int slotIndex, bool hasCursorItem,
                                 string cursorItemId, int cursorAmount,
                                 string slotItemId, int slotAmount)
    {
        if (hasCursorItem && !string.IsNullOrEmpty(slotItemId) &&
            cursorItemId == slotItemId)
        {
            if (!ItemCatalog.Instance.GetItem(slotItemId).IsStackable) return;
            // Добавляем один предмет к курсору из стопки
            if (slotAmount >= 1 && cursorAmount < _inventory.MaxStackSize) 
            {
                _inventory.Slots[slotIndex].Amount -= 1;
                InventoryCursor.Instance.SetCursorItem(cursorItemId, cursorAmount + 1);

                // Если в слоте не осталось предметов - очищаем его
                if (_inventory.Slots[slotIndex].Amount <= 0)
                {
                    _inventory.Slots[slotIndex].ItemId = null;
                    _inventory.Slots[slotIndex].Amount = 0;
                }

                UpdateInventoryUI(slotIndex);
            }
        }
    }

    /// <summary>
    /// Обрабатывает разделение стопки надвое путём нажатия пкм + ctrl.
    /// </summary>
    /// <param name="slotIndex">Id слота из которого берём предмет.</param>
    /// <param name="hasCursorItem">Флаг о наличии перетаскиваемого предмета.</param>
    /// <param name="cursorItemId">Id перетаскиваемого предмета.</param>
    /// <param name="cursorAmount">Количество перетаскиваемого предмета.</param>
    /// <param name="slotItemId">Id предмета в слоте.</param>
    /// <param name="slotAmount">Количество предметов в слоте.</param>
    private void HandleControlRightClick(int slotIndex, bool hasCursorItem,
                                       string cursorItemId, int cursorAmount,
                                       string slotItemId, int slotAmount)
    {
        if (!hasCursorItem && !string.IsNullOrEmpty(slotItemId))
        {
            // Берем половину стопки
            int amountToTake = Mathf.CeilToInt(slotAmount / 2f);
            int remainingAmount = slotAmount - amountToTake;

            InventoryCursor.Instance.SetCursorItem(slotItemId, amountToTake);
            _inventory.Slots[slotIndex].Amount = remainingAmount;
            UpdateInventoryUI(slotIndex);
        }
    }

    /// <summary>
    /// Возвращает предмет с курсора обратно в инвентарь.
    /// Вызывается при переключении вкладок и закрытии инфентаря.
    /// </summary>
    public void ReturnCursorItemToInventory()
    {
        if (!InventoryCursor.Instance.HasItem()) return;

        string itemId = InventoryCursor.Instance.GetItemId();
        int amount = InventoryCursor.Instance.GetAmount();

        // Пытаемся добавить предмет обратно в инвентарь
        bool success = _inventory.AddItem(itemId, amount);

        if (success)
        {
            Debug.Log($"Item {itemId} x{amount} returned to inventory");
            InventoryCursor.Instance.ClearCursor();
        }
        else
        {
            // Если не удалось добавить обратно - создаем предмет в мире
            DropCursorItem();
        }

        UpdateInventoryUI();
    }

    /// <summary>
    /// Выбрасывает предмет с курсора в мир.
    /// </summary>
    public void DropCursorItem()
    {
        if (!InventoryCursor.Instance.HasItem()) return;

        string itemId = InventoryCursor.Instance.GetItemId();
        int amount = InventoryCursor.Instance.GetAmount();

        Transform playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (playerTransform != null && ItemPrefab != null)
        {
            GameObject droppedItemGO = Instantiate(ItemPrefab, playerTransform.position, Quaternion.identity);
            WorldItem worldItem = droppedItemGO.GetComponent<WorldItem>();

            if (worldItem != null)
            {
                worldItem.SetItem(itemId, amount);

                Rigidbody2D rb = droppedItemGO.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    Vector3 throwDirection = (playerTransform.forward + Vector3.right * 0.5f).normalized;
                    rb.AddForce(throwDirection * 5f, ForceMode2D.Impulse);
                }
            }
        }

        OnItemDrop?.Invoke(itemId, amount);
        InventoryCursor.Instance.ClearCursor();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="itemId"></param>
    /// <param name="amount"></param>
    /// <returns></returns>
    public bool RemoveItem(string itemId, int amount)
    {
        bool result = _inventory.RemoveItem(itemId, amount);
        UpdateInventoryUI();
        return result;
    }

    public bool HasEnoughItems(string itemId, int amount)
    {
        return _inventory.HasEnoughItems(itemId, amount);
    }

    public int GetItemCount(string itemID)
    {
        return _inventory.GetItemCount(itemID);
    }


    /// <summary>
    /// Проверка предметов нужного типа в инвентаре.
    /// </summary>
    /// <param name="itemType">Нужный тип</param>
    public List<Item> CheckItemType(ItemType itemType)
    {
        List<Item> foundItems = new List<Item>();
        for (int i = 0; i < InventorySize; i++)
        {
            string itemId = _inventory.Slots[i].ItemId; 
            if (!string.IsNullOrEmpty(itemId))         
            {
                Item item = ItemCatalog.Instance.GetItem(itemId);
                if (item.Type == itemType)
                {
                    foundItems.Add(item);
                }
            }
        }
        return foundItems;
    }

    /// <summary>
    /// Проверка нужных предметов в инвентаре.
    /// </summary>
    /// <param name="itemType">Нужный тип</param>
    public bool CheckItem(string itemId)
    {
        for (int i = 0; i < InventorySize; i++)
        {
            
            if (!string.IsNullOrEmpty(itemId))         // если не нуль
            {
                if (itemId == _inventory.Slots[i].ItemId)
                {
                    return true;
                }
            }
        }
        return false;
    }
}
