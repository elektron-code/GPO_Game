using UnityEngine;
using System.Collections.Generic;

public class InventoryController : MonoBehaviour
{
    private static InventoryController _instance;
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

    public static InventoryController Instance { get { return _instance; } }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(this.gameObject); // Сохраняем между сценами
        }
    }
        void Start()
    {
        Inventory = new Inventory(InventorySize);
        CreateInventoryUI();

        AddItemToInventory("0001", 2000);
        AddItemToInventory("0001", 500);
        AddItemToInventory("0002", 100);
        AddItemToInventory("0003", 100);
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
    /// 
    /// </summary>
    /// <param name="itemId"></param>
    /// <param name="amount"></param>
    /// <returns></returns>
    public bool RemoveItem(string itemId, int amount)
    {
        bool result = Inventory.RemoveItem(itemId, amount);
        UpdateInventoryUI();
        return result;
    }

    public bool HasEnoughItems(string itemId, int amount)
    {
        return Inventory.HasEnoughItems(itemId, amount);
    }

    public int GetItemCount(string itemID)
    {
        return Inventory.GetItemCount(itemID);
    }
}

