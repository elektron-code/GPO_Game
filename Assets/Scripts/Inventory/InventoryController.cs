using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

public class InventoryController : MonoBehaviour, ISaveable
{
    /// <summary>
    /// Ссылка на инвентарь.
    /// </summary>
    [Inject] private IInventory _inventory;

    /// <summary>
    /// Ссылка на сервис с методами сохранения и загрузки данных.
    /// </summary>
    [Inject] private ISaveLoadService _saveLoadService;

    /// <summary>
    /// Размер инвентаря.
    /// </summary>
    public int InventorySize;

    /// <summary>
    /// Глобальная точка доступа к <see cref="InventoryController"/>.
    /// </summary>
    public static InventoryController Instance;

    /// <summary>
    /// Срабатывает при добавлении предмета в инвентарь.
    /// </summary>
    public Action<string, int> OnItemAdded;

    /// <summary>
    /// Срабатывает при выбрасывании предмета из инвентаря.
    /// </summary>
    public Action<string, int> OnItemDrop;

    [Inject] InventoryUIManager _uiManager;
    [Inject] ItemDropHandler _dropHandler;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        InventorySize = _inventory.InventorySize;

        // Регистрируем контроллер в системе сохранений
        _saveLoadService.Register(this);

        // Для тестов
        AddTestItems();
    }

    private void OnDestroy()
    {
        // Отписываемся при уничтожении объекта
        _saveLoadService?.Unregister(this);
    }

    private void AddTestItems()
    {
        AddItemToInventory("0002", 100);
        AddItemToInventory("0001", 950);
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
        AddItemToInventory("0001", 40000);
    }

    /// <summary>
    /// Полностью обновляет UI инвентаря (информацию о предметах) на основе текущих значений.
    /// </summary>
    public void UpdateInventoryUI()
    {
        _uiManager.UpdateAllSlots();
    }

    /// <summary>
    /// Обновляет UI инвентаря на основе текущих значений в выбранном слоте.
    /// </summary>
    /// <param name="slotId">Id слота для обновления UI.</param>
    public void UpdateInventoryUI(int slotId)
    {
        _uiManager.UpdateSlot(slotId);
    }

    /// <summary>
    /// Добавляет предмет в инвентарь в инвентарь.
    /// </summary>
    /// <param name="itemId">ID добавляемого предмета.</param>
    /// <param name="amount">Количество добавляемого предмета.</param>
    /// <returns>true если успешно, иначе false.</returns>
    public bool AddItemToInventory(string itemId, int amount = 1)
    {
        bool result = false;
        int added = _inventory.AddItem(itemId, amount);

        UpdateInventoryUI();

        if (added > 0)
        {
            OnItemAdded?.Invoke(itemId, added);

            // Если добавили не всё, можно вызвать событие о частичном добавлении
            if (added == amount)
            {
                result = true;
            }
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
    /// Возвращает предмет с курсора обратно в инвентарь.
    /// Вызывается при переключении вкладок и закрытии инфентаря.
    /// </summary>
    public void ReturnCursorItemToInventory()
    {
        _dropHandler.ReturnCursorItemToInventory();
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

    /// <summary>
    /// Реализует метод сохранения интерфейса ISaveable.
    /// </summary>
    /// <param name="data"></param>
    public void SaveData(GameData data)
    {
        data.InventorySlots.Clear();

        // Копируем данные каждого слота инвентаря
        foreach (var slot in _inventory.Slots)
        {
            // Используем конструктор копирования из InventorySlotData
            data.InventorySlots.Add(new InventorySlotData(slot));
        }
    }

    /// <summary>
    /// Реализует метод загрузки интерфейса ISaveable.
    /// </summary>
    /// <param name="data"></param>
    public void LoadData(GameData data)
    {
        if (data.InventorySlots == null || data.InventorySlots.Count == 0) return;

        // Восстанавливаем данные в слотах
        for (int i = 0; i < _inventory.InventorySize; i++)
        {
            if (i < data.InventorySlots.Count)
            {
                _inventory.Slots[i].ItemId = data.InventorySlots[i].ItemId;
                _inventory.Slots[i].Amount = data.InventorySlots[i].Amount;
            }
        }

        // Обновляем визуальную часть инвентаря после загрузки
        InventoryController.Instance.UpdateInventoryUI();
    }
}
