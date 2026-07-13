using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory: IInventory
{
    private IItemCatalog _itemCatalog;

    /// <summary>
    /// Список с данными в слотах инвентаря.
    /// </summary>
    private List<InventorySlotData> _slots;

    /// <summary>
    /// Размер инвентаря.
    /// </summary>
    private int _inventorySize = 60;

    /// <summary>
    /// Максимальное количество предмета в одном слоте.
    /// </summary>
    private int _maxStackSize = 999;

    /// <summary>
    /// Возвращает список с данными в слотах инвентаря.
    /// </summary>
    public List<InventorySlotData> Slots => _slots;

    /// <summary>
    /// Возвращает размер инвентаря. 
    /// </summary>
    public int InventorySize => _inventorySize;

    /// <summary>
    /// Максимальная вместимость одного слота.
    /// </summary>
    public int MaxStackSize => _maxStackSize;

    /// <summary>
    /// Уведомялет UI об изменениях в слотах.
    /// </summary>
    public event Action<int> OnSlotChanged;

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Inventory"/>.
    /// </summary>
    /// <param name="size"></param>
    public Inventory(IItemCatalog itemCatalog)
    {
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
    /// Удаляет предмет из инвентаря (проверяет наличие предмета в инвентаре и удаляет если нашёл).
    /// </summary>
    /// <param name="itemId">Id удаляемого предмета.</param>
    /// <param name="amount">Количество удаляемого предмета.</param>
    /// <returns>true, если успешно, иначе false.</returns>
    public bool RemoveItem(string itemId, int amount = 1)
    {
        if (string.IsNullOrEmpty(itemId)) return false;

        for (int i = 0; i < _inventorySize; i++)
        {
            if (_slots[i].ItemId == itemId)
            {
                if (_slots[i].Amount > amount)
                {
                    _slots[i].Amount -= amount;

                    OnSlotChanged?.Invoke(i);

                    return true;
                }
                else
                {
                    amount -= _slots[i].Amount;
                    _slots[i].ItemId = null; // Слот теперь пустой
                    _slots[i].Amount = 0;

                    OnSlotChanged?.Invoke(i);

                    if (amount <= 0) return true; // Удалили все из слота и все, что нужно
                }
            }
        }

        return false; // Не нашли предмет или недостаточно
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
    /// <returns>Количество не удалённых предметов.</returns>
    public int RemoveItemAtSlot(int slotId, int amount)
    {
        if (_slots[slotId].Amount > amount)
        {
            _slots[slotId].Amount -= amount;

            OnSlotChanged?.Invoke(slotId);

            return 0;
        }
        else
        {
            amount -= _slots[slotId].Amount;
            _slots[slotId].ItemId = null; // Слот теперь пустой
            _slots[slotId].Amount = 0;

            OnSlotChanged?.Invoke(slotId);

            return amount;
        }
    }

    public bool CanBeAdded(string itemId)
    {
        if (string.IsNullOrEmpty(itemId)) return false;

        Item item = _itemCatalog.GetItem(itemId);
        if (item == null) return false;

        if (item.IsStackable)
        {
            // Проверяем, есть ли место в существующих стаках
            foreach (var slot in _slots)
            {
                if (slot.ItemId == itemId && slot.Amount < _maxStackSize)
                {
                    return true; // Есть место в существующем стаке
                }
            }

            // Проверяем, есть ли пустые слоты для новых стаков
            foreach (var slot in _slots)
            {
                if (string.IsNullOrEmpty(slot.ItemId))
                {
                    return true; // Есть пустой слот
                }
            }

            return false; // Нет места
        }
        else
        {
            // Для нестакающихся предметов проверяем пустые слоты
            foreach (var slot in _slots)
            {
                if (string.IsNullOrEmpty(slot.ItemId))
                {
                    return true; // Есть пустой слот
                }
            }
            return false;
        }
    }

    /// <summary>
    /// Возвращает ID предмета из слота.
    /// </summary>
    /// <param name="slotIndex">Инедкс слота в инвентаре.</param>
    /// <returns>ID предмета из слота.</returns>
    public string GetItemId(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= _inventorySize)
        {
            Debug.LogError("Invalid slot index!");
            return null;
        }

        return _slots[slotIndex].ItemId;
    }

    /// <summary>
    /// Возвращает количество предмета в слоте.
    /// </summary>
    /// <param name="slotIndex">Инедкс слота в инвентаре.</param>
    /// <returns>Количество предмета в слоте.</returns>
    public int GetItemCount(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= _inventorySize)
        {
            Debug.LogError("Invalid slot index!");
            return 0;
        }

        return _slots[slotIndex].Amount;
    }

    public int GetItemCount(string itemId)
    {
        int totalAmount = 0;

        // Проходим по всем слотам инвентаря
        for (int i = 0; i < _inventorySize; i++)
        {
            if (_slots[i].ItemId == itemId)
            {
                totalAmount += _slots[i].Amount;
            }
        }

        return totalAmount;
    }

    public bool HasEnoughItems(string itemId, int amount)
    {
        if (string.IsNullOrEmpty(itemId)) return false;

        int totalAmount = 0;
        for (int i = 0; i < _inventorySize; i++)
        {
            if (_slots[i].ItemId == itemId)
            {
                totalAmount += _slots[i].Amount;
            }
        }

        return totalAmount >= amount;
    }
}