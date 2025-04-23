using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryController : MonoBehaviour
{
    public Inventory Inventory; // Ссылка на модель инвентаря
    public Transform HotBarPanel; // Ссылка на панель инвентаря в UI
    public Transform InventoryPanel; // Ссылка на панель инвентаря в UI
    public GameObject InventorySlotPrefab; // Префаб слота инвентаря
    public int InventorySize; // Размер инвентаря

    private List<InventorySlot> _slots = new List<InventorySlot>();

    void Start()
    {
        Inventory = new Inventory(InventorySize);
        CreateInventoryUI();

        AddItemToInventory(new Resource("wood_001", "Wood", "A basic resource.", "Sprites/Icons/Items/Resources/Wood", true, ResourceType.Wood), 1);
        AddItemToInventory(new Resource("stone_001", "Stone", "Another basic resource.", "Sprites/Icons/Items/Resources/Stone", true, ResourceType.Stone), 21);
        AddItemToInventory(new Weapon("sword_001", "Rusted Sword", "Old rusted sword.", "Sprites/Icons/Items/Weapons/item1", false, WeaponType.Sword, 5), 1);
        AddItemToInventory(new Tool("tool_001", "Rusted Pickaxe", "Old rusted pickaxe.", "Sprites/Icons/Items/Tools/item21", false, ToolType.Pickaxe, 5), 1);
    }

    // Создает UI инвентаря, заполняя панель слотами
    private void CreateInventoryUI()
    {
        for (int i = 0; i < InventorySize; i++)
        {
            Transform panel = (i < 10) ? HotBarPanel : InventoryPanel; // Выбор панели для добавления слота
            GameObject slotGO = Instantiate(InventorySlotPrefab, panel);
            InventorySlot slot = slotGO.GetComponent<InventorySlot>();
            slot.slotIndex = i;
            _slots.Add(slot);
        }
        UpdateInventoryUI();
    }

    // Обновляет UI инвентаря на основе данных из модели
    public void UpdateInventoryUI()
    {
        for (int i = 0; i < InventorySize; i++)
        {
            InventorySlotData slotData = Inventory.Slots[i];
            if (slotData.Item != null)
            {
                _slots[i].SetItem(slotData.Item, slotData.Amount);
            }
            else
            {
                _slots[i].ClearSlot();
            }
        }
    }

    // Обрабатывает событие перетаскивания предмета
    public void HandleItemDrop(int sourceSlotIndex, int destinationSlotIndex)
    {
        Inventory.MoveItem(sourceSlotIndex, destinationSlotIndex);
        UpdateInventoryUI();
    }

    // Публичный метод для добавления предмета в инвентарь (например, из лута)
    public void AddItemToInventory(Item item, int amount = 1)
    {
        Inventory.AddItem(item, amount);
        UpdateInventoryUI();
    }
}
