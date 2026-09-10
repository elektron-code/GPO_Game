using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

/// <summary>
/// Управляет созданием и обновлением UI инвентаря.
/// </summary>
public class InventoryUIManager : MonoBehaviour
{
    [SerializeField] private Transform _inventoryHotBarPanel;
    [SerializeField] private Transform _hotBarPanel;
    [SerializeField] private Transform _inventoryPanel;
    [SerializeField] private GameObject _inventorySlotPrefab;
    [SerializeField] private GameObject _hotbarSlotPrefab;

    private List<InventorySlot> _slots = new();
    private List<HotbarSlot> _hotbarSlots = new();

    [Inject] private IInventory _inventory;
    [Inject] private IItemCatalog _itemCatalog;
    [Inject] private IObjectResolver _container; 

    public List<InventorySlot> Slots => _slots;
    public List<HotbarSlot> HotbarSlots => _hotbarSlots;

    private void Start()
    {
        CreateInventoryUI();
        UpdateAllSlots();
        _inventory.OnSlotChanged += OnSlotChanged;
    }

    private void CreateInventoryUI()
    {
        //Слоты в инвентаре
        for (int i = 0; i < _inventory.InventorySize; i++)
        {
            Transform panel = i < 10 ? _inventoryHotBarPanel : _inventoryPanel;
            GameObject slotGO = _container.Instantiate(_inventorySlotPrefab, panel);
            InventorySlot slot = slotGO.GetComponent<InventorySlot>();
            slot.SlotIndex = i;
            _slots.Add(slot);
        }

        // Слоты хотбара
        for (int i = 0; i < 10; i++)
        {
            GameObject slotGO = _container.Instantiate(_hotbarSlotPrefab, _hotBarPanel);
            HotbarSlot slot = slotGO.GetComponent<HotbarSlot>();
            slot.SlotIndex = i;
            slot.InventorySlot = _slots[i];
            slot.UpdateImage();
            _hotbarSlots.Add(slot);
        }
    }

    private void OnSlotChanged(int slotIndex)
    {
        UpdateSlot(slotIndex);
    }

    private void OnDestroy()
    {
        _inventory.OnSlotChanged -= OnSlotChanged;
    }

    public void UpdateSlot(int slotIndex)
    {
        string itemId = _inventory.GetItemId(slotIndex);
        int amount = _inventory.GetItemCount(slotIndex);
        Item item = _itemCatalog.GetItem(itemId);
        _slots[slotIndex].SetItem(item, amount);

        if (slotIndex < 10)
            _hotbarSlots[slotIndex].UpdateImage();
    }

    public void UpdateAllSlots()
    {
        for (int i = 0; i < _inventory.InventorySize; i++)
            UpdateSlot(i);
    }
    public void UpdateHotbarSlots()
    {
        for (int i = 0; i < 10; i++)
            UpdateSlot(i);
    }
}