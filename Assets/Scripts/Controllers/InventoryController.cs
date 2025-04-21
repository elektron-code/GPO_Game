using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryController : MonoBehaviour
{
    public Inventory inventory; // Ссылка на модель инвентаря
    public Transform HotBarPanel; // Ссылка на панель инвентаря в UI
    public Transform InventoryPanel; // Ссылка на панель инвентаря в UI
    public GameObject inventorySlotPrefab; // Префаб слота инвентаря
    public int inventorySize; // Размер инвентаря

    private List<InventorySlot> _slots = new List<InventorySlot>();

    void Start()
    {
        inventory = new Inventory(inventorySize);
        CreateInventoryUI();

        AddItemToInventory(new Resource("wood_001", "Wood", "A basic resource.", "Sprites/Icons/Items/Resources/Wood", true, ResourceType.Wood), 1);
        AddItemToInventory(new Resource("stone_001", "Stone", "Another basic resource.", "Sprites/Icons/Items/Resources/Kapusta", true, ResourceType.Stone), 21);
        AddItemToInventory(new Weapon("sword_001", "Rusted Sword", "Old rusted sward.", "Sprites/Icons/Items/Weapons/item1", false, WeaponType.Sword, 5), 1);
        AddItemToInventory(new Weapon("sword_001", "Rusted Sword", "Old rusted sward.", "Sprites/Icons/Items/Weapons/item1", false, WeaponType.Sword, 5), 1);
    }

    // Создает UI инвентаря, заполняя панель слотами
    private void CreateInventoryUI()
    {
        for (int i = 0; i < inventorySize; i++)
        {
            Transform panel = (i < 10) ? HotBarPanel : InventoryPanel; // Выбор панели для добавления слота
            GameObject slotGO = Instantiate(inventorySlotPrefab, panel);
            InventorySlot slot = slotGO.GetComponent<InventorySlot>();
            slot.slotIndex = i;
            _slots.Add(slot);
        }
        UpdateInventoryUI();
    }

    // Обновляет UI инвентаря на основе данных из модели
    public void UpdateInventoryUI()
    {
        for (int i = 0; i < inventorySize; i++)
        {
            InventorySlotData slotData = inventory.Slots[i];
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
        inventory.MoveItem(sourceSlotIndex, destinationSlotIndex);
        UpdateInventoryUI();
    }

    // Публичный метод для добавления предмета в инвентарь (например, из лута)
    public void AddItemToInventory(Item item, int amount = 1)
    {
        inventory.AddItem(item, amount);
        UpdateInventoryUI();
    }
}
