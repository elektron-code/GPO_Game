using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryController : MonoBehaviour
{
    public Inventory inventory; // Ссылка на инвентарь
    public GameObject inventorySlotPrefab; // Префаб ячейки инвентаря
    public Transform HotBarPanel; // Верхние ячейки инвентаря
    public Transform InventoryPanel; // Нижние ячейки инвентаря

    private List<InventorySlot> _inventorySlots = new List<InventorySlot>(); // Список ячеек инвентаря

    private void Start()
    {
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        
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