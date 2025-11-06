using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.InputSystem.Processors;

public class InventoryController : MonoBehaviour
{
    /// <summary>
    /// Список слотов инвентаря (содержат именно UI часть).
    /// Вся логика в Inventory.
    /// </summary>
    private List<InventorySlot> _slots = new List<InventorySlot>();

    /// <summary>
    /// Ссылка на инвентарь.
    /// </summary>
    public Inventory Inventory;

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
    /// Размер инвентаря.
    /// </summary>
    public int InventorySize;

    void Start()
    {
        Inventory = new Inventory(InventorySize);
        CreateInventoryUI();

        AddItemToInventory("0001", 2000);
        AddItemToInventory("0001", 500);
        AddItemToInventory("0002", 3);
        AddItemToInventory("0003", 4);
        AddItemToInventory("0004", 1);
        AddItemToInventory("0004", 1);
        AddItemToInventory("0005", 1);
        AddItemToInventory("0006", 20);
        AddItemToInventory("0007", 20);
        AddItemToInventory("0008", 20);
        AddItemToInventory("0009", 20);
    }

    /// <summary>
    /// Создает UI инвентаря, заполняя панели слотами.
    /// </summary>
    private void CreateInventoryUI()
    {
        for (int i = 0; i < InventorySize; i++)
        {
            Transform panel = (i < 10) ? HotBarPanel : InventoryPanel;

            GameObject slotGO = Instantiate(InventorySlotPrefab, panel);

            InventorySlot slot = slotGO.GetComponent<InventorySlot>();
            slot.SlotIndex = i;
            _slots.Add(slot);
        }
        Debug.Log("Inventory created");
        UpdateInventoryUI();
    }

    /// <summary>
    /// Обновляет UI инвентаря на основе текущих значений.
    /// </summary>
    public void UpdateInventoryUI()
    {
        for (int i = 0; i < InventorySize; i++)
        {
            string itemId = Inventory.Slots[i].ItemId;
            int amount = Inventory.Slots[i].Amount;

            // Передаем ID предмета и количество
            _slots[i].SetItem(itemId, amount);
        }
    }

    /// <summary>
    /// Обрабатывает событие перетаскивания предмета.
    /// </summary>
    /// <param name="sourceSlotIndex">Индекс исходного слота.</param>
    /// <param name="destinationSlotIndex">Индекс нового слота.</param>
    public void HandleItemDrop(int sourceSlotIndex, int destinationSlotIndex)
    {
        Inventory.MoveItem(sourceSlotIndex, destinationSlotIndex);
        UpdateInventoryUI();
    }

    /// <summary>
    /// Добавляет предмет в инвентарь в инвентарь.
    /// </summary>
    /// <param name="itemId">ID добавляемого предмета.</param>
    /// <param name="amount">Количество добавляемого предмета.</param>
    /// <returns>true если успешно, иначе false.</returns>
    public bool AddItemToInventory(string itemId, int amount = 1)
    {
        bool result = Inventory.AddItem(itemId, amount);
        UpdateInventoryUI();
        return result;
    }

    /// <summary>
    /// Удаляет предмет из определённого слота инвентаря.
    /// </summary>
    /// <param name="slotId">ID слота из которого удаляем предмет.</param>
    /// <returns>true если успешно, иначе false.</returns>
    public bool RemoveItemFromInventorySlot(int slotId)
    {
        bool result = Inventory.RemoveItemAtSlot(slotId);
        UpdateInventoryUI();
        return result;
    }

    /// <summary>
    /// Проверка предметов нужного типа в инвентаре
    /// </summary>
    /// <param name="itemType">Нужный тип</param>
    public List<Item> CheckItemType(ItemType itemType)
    {
        List<Item> foundItems = new List<Item>();
        for (int i = 0; i < InventorySize; i++)
        {
            string itemId = Inventory.Slots[i].ItemId; // берем ид от слота в инвентаре
            if (!string.IsNullOrEmpty(itemId))         // если не нуль
            {
                Item item = ItemController.Instance.GetItem(itemId);
                if (item.Type == itemType)             // если совпадает
                {
                    foundItems.Add(item);
                }
            }
        }
        return foundItems;
    }

    /// <summary>
    /// Проверка нужных предметов в инвентаре
    /// </summary>
    /// <param name="itemType">Нужный тип</param>
    public bool CheckItem(string itemId)
    {
        for (int i = 0; i < InventorySize; i++)
        {
            
            if (!string.IsNullOrEmpty(itemId))         // если не нуль
            {
                if (itemId == Inventory.Slots[i].ItemId)
                {
                    return true;
                }
            }
        }
        return false;
    }
}
