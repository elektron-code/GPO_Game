using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryController : MonoBehaviour
{
    private int _inventorySize;
    public Inventory inventory; // Ссылка на инвентарь
    public GameObject inventorySlotPrefab; // Префаб ячейки инвентаря
    public Transform HotBarPanel; // Верхние ячейки инвентаря
    public Transform InventoryPanel; // Нижние ячейки инвентаря

    private List<InventorySlot> _inventorySlots; // Список ячеек инвентаря

    private void Start()
    {
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        //Инициализируем слоты инвентаря.
        _inventorySize = inventory.InventorySize;
        _inventorySlots = new List<InventorySlot>(_inventorySize);
        for (int i = 0; i < _inventorySize; i++)
        {
            Transform panel = (i < 10) ? HotBarPanel : InventoryPanel; // Выбор панели
            GameObject slotGO = Instantiate(inventorySlotPrefab, panel);
            InventorySlot slot = slotGO.GetComponent<InventorySlot>();

            if (slot != null)
            {
                _inventorySlots.Add(slot);
                slot.SlotIndex = i; 

                slot.Icon = slot.transform.GetChild(0).GetComponent<Image>();
            }
        }
        LoadTestItems();
        UpdateAllSlotsUI();
    }

    /// <summary>
    /// Обновляет UI все слотов инвентаря
    /// </summary>
    public void UpdateAllSlotsUI()
    {
        for (int i = 0; i < _inventorySlots.Count; i++)
        {
            UpdateSlotUI(i);
        }
    }

    /// <summary>
    /// Обновляет UI конкретного слота инвентаря
    /// </summary>
    /// <param name="index"></param>
    private void UpdateSlotUI(int index)
    {
        Item item = inventory.Items[index];
        InventorySlot slot = _inventorySlots[index];

        if (item != null)
        {
            if (slot.Icon != null)
            {
                slot.SetItem(item); 
            }
            else
            {
                Debug.LogError("Could not load sprite at path: " + item.IconPath);
                slot.ClearSlot();
            }
        }
        else
        {
            slot.ClearSlot(); // Очищаем иконку, если ячейка пуста
        }
    }

    /// <summary>
    /// Adds a specific item into inventory
    /// </summary>
    /// <param name="item"></param>
    public bool AddItem(Item item)
    {
        if (inventory != null)
        {
            return inventory.AddItem(item);
        }
        return false;
    }

    /// <summary>
    /// Loads test items into inventory for testing purposes
    /// </summary>
    private void LoadTestItems()
    {
        Resource wood = new Resource("wood_001", "Wood", "A basic resource.", "Sprites/Icons/Items/Resources/Wood", true, ResourceType.Wood);
        Resource stone = new Resource("stone_001", "Stone", "Another basic resource.", "Sprites/Icons/Items/Resources/Kapusta", true, ResourceType.Stone);

        inventory.AddItem(wood);
        inventory.AddItem(stone);
    }
}