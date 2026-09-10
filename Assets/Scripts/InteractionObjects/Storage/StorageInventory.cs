using System;
using System.Collections.Generic;
using UnityEngine;

public class StorageInventory
{
    private IItemCatalog _itemCatalog;

    private List<InventorySlotData> _slots;
    private int _inventorySize = 20;
    private int _maxStackSize = 999;

    public int MaxStackSize => _maxStackSize;
    public List<InventorySlotData> Slots => _slots;

    /// <summary>
    /// Уведомялет UI об изменениях в слотах.
    /// </summary>
    public event Action<int> OnSlotChanged;

    public StorageInventory(int size, IItemCatalog itemCatalog)
    {
        _inventorySize = size;

        _slots = new List<InventorySlotData>(_inventorySize);
        for (int i = 0; i < _inventorySize; i++)
        {
            _slots.Add(new InventorySlotData()); // Создаем пустые слоты
        }

        _itemCatalog = itemCatalog;
    }

    /// <summary>
    /// Добавляет предмет в инвентарь.
    /// </summary>
    /// <param name="itemId">Id добавляемого предмета.</param>
    /// <param name="amount">Количество добавляемого предмета.</param>
    /// <returns>Добавленное в инвентарь кол-во предметов.</returns>
    public int AddItem(string itemId, int amount = 1)
    {
        if (string.IsNullOrEmpty(itemId)) return 0;

        Item item = _itemCatalog.GetItem(itemId);
        if (item == null)
        {
            Debug.LogError($"Item with ID {itemId} not found!");
            return 0;
        }

        // Сколько уже добавили
        int isAdd = 0;

        if (item.IsStackable)
        {
            // 1. Сначала ищем существующие стаки, если предмет стакающийся
            for (int i = 0; i < _inventorySize; i++)
            {
                var slot = _slots[i];
                if (slot.ItemId == itemId && slot.Amount < _maxStackSize)
                {
                    int spaceInStack = _maxStackSize - slot.Amount;
                    int amountToAdd = Mathf.Min(amount, spaceInStack);

                    slot.Amount += amountToAdd;
                    amount -= amountToAdd; // Уменьшаем количество, которое осталось добавить

                    isAdd += amountToAdd;

                    OnSlotChanged?.Invoke(i);
                    if (amount <= 0)
                    {
                        return isAdd;
                    }
                }
            }

            // 2. Если остались предметы, ищем пустые слоты и создаем новые стаки
            for (int i = 0; i < _inventorySize; i++)
            {
                if (string.IsNullOrEmpty(_slots[i].ItemId))
                {
                    // Сколько можно добавить в этот новый стак (не больше amount и maxStackSize)
                    int amountToAdd = Mathf.Min(amount, _maxStackSize);

                    _slots[i].ItemId = itemId;
                    _slots[i].Amount = amountToAdd;

                    amount -= amountToAdd; // Обновляем остаток

                    isAdd += amountToAdd;

                    OnSlotChanged?.Invoke(i);

                    if (amount <= 0)
                    {
                        return isAdd; // Все предметы добавлены
                    }
                }
            }
        }
        else
        {
            //Добавляем нестакающийся предмет.
            for (int i = 0; i < _inventorySize; i++)
            {
                if (string.IsNullOrEmpty(_slots[i].ItemId))
                {
                    _slots[i].ItemId = itemId;
                    _slots[i].Amount = 1;

                    isAdd += 1;

                    OnSlotChanged?.Invoke(i);

                    if (isAdd >= amount)
                        return isAdd;
                }
            }
            return isAdd;
        }

        // Если нет свободных слотов или мест в стаках
        Debug.Log("No space in inventory!");
        return isAdd;
    }

    /// <summary>
    /// Добавляет предмет в заданный слот.
    /// </summary>
    /// <param name="itemId"></param>
    /// <param name="amount"></param>
    /// <param name="slotId"></param>
    /// <returns></returns>
    public bool AddItemToSlot(string itemId, int amount, int slotId)
    {
        if (slotId > _slots.Count) return false;

        if (_slots[slotId].ItemId == null)
        {
            _slots[slotId].ItemId = itemId;
            _slots[slotId].Amount = amount;

            OnSlotChanged?.Invoke(slotId);

            return true;
        }

        return false;
    }

    /// <summary>
    /// Удаляет предмет из слота инвентаря.
    /// </summary>
    /// <param name="slotId">Индекс слота из которого удаляется предмет.</param>
    /// <returns>true, если успешно, иначе false.</returns>
    public bool RemoveItemAtSlot(int slotId)
    {
        if (_slots[slotId].ItemId != null)
        {
            _slots[slotId].ItemId = null;
            _slots[slotId].Amount = 0;

            OnSlotChanged?.Invoke(slotId);

            return true;
        }
        return false;
    }

    /// <summary>
    /// Удаляет заднное количество предметов из слота инвентаря.
    /// </summary>
    /// <param name="slotId"></param>
    /// <param name="amount"></param>
    /// <returns></returns>
    public bool RemoveItemAtSlot(int slotId, int amount)
    {
        if (_slots[slotId].Amount > amount)
        {
            _slots[slotId].Amount -= amount;

            OnSlotChanged?.Invoke(slotId);

            return true;
        }
        else
        {
            amount -= _slots[slotId].Amount;
            _slots[slotId].ItemId = null; // Слот теперь пустой
            _slots[slotId].Amount = 0;

            OnSlotChanged?.Invoke(slotId);

            if (amount <= 0) return true; // Удалили все из слота и все, что нужно
        }
        return false;
    }

    public string GetItemId(int slotId)
    {
        return _slots[slotId].ItemId;
    }

    public int GetItemCount(int slotId)
    {
        return _slots[slotId].Amount;
    }
}
