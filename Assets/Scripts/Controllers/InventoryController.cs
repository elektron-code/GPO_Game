using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using static UnityEditor.Progress;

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

        AddItemToInventory("0001", 2);
        AddItemToInventory("0002", 3);
        AddItemToInventory("0003", 4);
        AddItemToInventory("0004", 1);
        AddItemToInventory("0004", 1);
        AddItemToInventory("0005", 1);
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
            string itemId = Inventory.Slots[i].ItemId;
            int amount = Inventory.Slots[i].Amount;
            _slots[i].SetItem(itemId, amount); // Передаем ID предмета и количество
        }
    }

    // Обрабатывает событие перетаскивания предмета
    public void HandleItemDrop(int sourceSlotIndex, int destinationSlotIndex)
    {
        Inventory.MoveItem(sourceSlotIndex, destinationSlotIndex);
        UpdateInventoryUI();
    }

    // Публичный метод для добавления предмета в инвентарь (например, из лута)
    public void AddItemToInventory(string itemId, int amount = 1)
    {
        Inventory.AddItem(itemId, amount);
        UpdateInventoryUI();
    }
}
