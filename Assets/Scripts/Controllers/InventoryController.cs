using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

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

    /// <summary>
    /// 
    /// </summary>
    public static InventoryController Instance;

    private void Awake()
    {
        Instance = this; 
    }

    private void Start()
    {
        Inventory = new Inventory(InventorySize);
        CreateInventoryUI();

        // Для тестов
        AddItemToInventory("0001", 2000);
        AddItemToInventory("0001", 500);
        AddItemToInventory("0002", 3);
        AddItemToInventory("0003", 4);
        AddItemToInventory("0004", 1);
        AddItemToInventory("0004", 1);
        AddItemToInventory("0005", 1);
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
        UpdateInventoryUI();
    }

    /// <summary>
    /// Полностью обновляет UI инвентаря (информацию о предметах) на основе текущих значений.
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
    /// Обновляет UI инвентаря на основе текущих значений в выбранном слоте.
    /// </summary>
    /// <param name="slotId">Id слота для обновления UI.</param>
    public void UpdateInventoryUI(int slotId)
    {
        //Обновляем информацию в первом слоте
        string itemId = Inventory.Slots[slotId].ItemId;
        int amount = Inventory.Slots[slotId].Amount;

        // Передаем ID предмета и количество
        _slots[slotId].SetItem(itemId, amount);
    }

    /// <summary>
    /// Обрабатывает событие перетаскивания предмета.
    /// </summary>
    /// <param name="sourceSlotIndex">Индекс исходного слота.</param>
    /// <param name="destinationSlotIndex">Индекс нового слота.</param>
    public bool HandleItemDrop(int sourceSlotIndex, int destinationSlotIndex)
    {
        bool result = Inventory.MoveItem(sourceSlotIndex, destinationSlotIndex);
        UpdateInventoryUI(sourceSlotIndex);
        UpdateInventoryUI(destinationSlotIndex);
        return result;
    }

    /// <summary>
    /// Обрабатывает событие перетаскивания предмета.
    /// </summary>
    /// <param name="sourceSlotIndex"></param>
    /// <param name="destinationSlotIndex"></param>
    /// <param name="amount"></param>
    public bool HandleItemDrop(int sourceSlotIndex, int destinationSlotIndex, int amount)
    {
        bool result = Inventory.MoveItem(sourceSlotIndex, destinationSlotIndex, amount);
        UpdateInventoryUI(sourceSlotIndex);
        UpdateInventoryUI(destinationSlotIndex);
        return result;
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
        UpdateInventoryUI(slotId);
        return result;
    }

    public Image GetSprite(int inventorySlotId)
    {
        return _slots[inventorySlotId].ItemImage;
    }
}
