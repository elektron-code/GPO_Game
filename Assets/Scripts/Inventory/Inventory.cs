using System.Collections.Generic;
using UnityEngine;

public class Inventory
{
    /// <summary>
    /// Список с данными в слотах инвентаря.
    /// </summary>
    private List<InventorySlotData> _slots;

    /// <summary>
    /// Размер инвентаря.
    /// </summary>
    private int _inventorySize;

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

    public int MaxStackSize => _maxStackSize;

    private IItemCatalog _itemCatalog;

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Inventory"/>.
    /// </summary>
    /// <param name="size"></param>
    public Inventory(int size, IItemCatalog itemCatalog)
    {
        _inventorySize = size;
        _slots = new List<InventorySlotData>(size);
        for (int i = 0; i < size; i++)
        {
            _slots.Add(new InventorySlotData()); // Создаем пустые слоты
        }

        _itemCatalog = itemCatalog;
    }

    /// <summary>
    /// Добавляет предмет в инвентарь.
    /// При попытке добавить за раз несколько нескающихся предметов добавится только один.
    /// </summary>
    /// <param name="itemId">Id добавляемого предмета.</param>
    /// <param name="amount">Количество добавляемого предмета.</param>
    /// <returns></returns>
    public bool AddItem(string itemId, int amount = 1)
    {
        if (string.IsNullOrEmpty(itemId)) return false;

        Item item = _itemCatalog.GetItem(itemId);
        if (item == null)
        {
            Debug.LogError($"Item with ID {itemId} not found!");
            return false;
        }

        if (item.IsStackable)
        {
            // 1. Сначала ищем существующие стаки, если предмет стакающийся
            foreach (var slot in _slots)
            {
                if (slot.ItemId == itemId && slot.Amount < _maxStackSize)
                {
                    int spaceInStack = _maxStackSize - slot.Amount;
                    int amountToAdd = Mathf.Min(amount, spaceInStack);

                    slot.Amount += amountToAdd;
                    amount -= amountToAdd; // Уменьшаем количество, которое осталось добавить

                    if (amount <= 0)
                    {
                        return true;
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

                    if (amount <= 0)
                    {
                        return true; // Все предметы добавлены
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
                    break;
                }
            }
            return true;
        }

        // Если нет свободных слотов или мест в стаках
        Debug.Log("No space in inventory!");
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
                    return true;
                }
                else
                {
                    amount -= _slots[i].Amount;
                    _slots[i].ItemId = null; // Слот теперь пустой
                    _slots[i].Amount = 0;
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
            return true;
        }
        return false;
    }
    
    public bool RemoveItemAtSlot(int slotId, int amount)
    {
        if (_slots[slotId].Amount > amount)
        {
            _slots[slotId].Amount -= amount;
            return true;
        }
        else
        {
            amount -= _slots[slotId].Amount;
            _slots[slotId].ItemId = null; // Слот теперь пустой
            _slots[slotId].Amount = 0;
            if (amount <= 0) return true; // Удалили все из слота и все, что нужно
        }
        return false;
    }

    /// <summary>
    /// Полностью перемещает стопку предметов из одного слота в другой.
    /// </summary>
    /// <param name="sourceSlotIndex">Индекс исходного слота.</param>
    /// <param name="destinationSlotIndex">Индекс нового слота.</param>
    /// <returns>true, если успешно, иначе false.</returns>
    public bool MoveItem(int sourceSlotIndex, int destinationSlotIndex)
    {
        if (sourceSlotIndex < 0 || sourceSlotIndex >= _inventorySize ||
            destinationSlotIndex < 0 || destinationSlotIndex >= _inventorySize)
        {
            Debug.LogError("Invalid slot index!");
            return false;
        }

        InventorySlotData sourceSlot = _slots[sourceSlotIndex];
        InventorySlotData destinationSlot = _slots[destinationSlotIndex];

        // Обрабатываем разные случаи перемещения:
        // 1. destination пустой: просто перемещаем
        // 2. destination содержит предмет того же типа и стакающийся: добавляем в стак
        // 3. destination содержит предмет другого типа: меняем местами

        if (string.IsNullOrEmpty(destinationSlot.ItemId))
        {
            // Destination пустой, просто перемещаем
            _slots[destinationSlotIndex] = sourceSlot;
            _slots[sourceSlotIndex] = new InventorySlotData(); // Очищаем исходный слот
            return true;
        }
        else if (sourceSlot.ItemId == destinationSlot.ItemId)
        {
            // Destination содержит предмет того же типа и стакающийся
            Item item = _itemCatalog.GetItem(sourceSlot.ItemId);
            if (item != null && item.IsStackable)
            {
                int spaceInStack = _maxStackSize - destinationSlot.Amount;
                int amountToMove = Mathf.Min(sourceSlot.Amount, spaceInStack);

                destinationSlot.Amount += amountToMove;
                sourceSlot.Amount -= amountToMove;

                if (sourceSlot.Amount <= 0)
                {
                    _slots[sourceSlotIndex] = new InventorySlotData(); // Очищаем исходный слот
                    return true;
                }
                return false;
            }
            else
            {
                // Destination содержит нестакающийся предмет, меняем местами
                InventorySlotData temp = destinationSlot;
                _slots[destinationSlotIndex] = sourceSlot;
                _slots[sourceSlotIndex] = temp;
            }
        }
        else
        {
            // Destination содержит предмет другого типа, меняем местами
            InventorySlotData temp = destinationSlot;
            _slots[destinationSlotIndex] = sourceSlot;
            _slots[sourceSlotIndex] = temp;
        }

        return true;
    }

    /// <summary>
    /// Перемещает часть стопки предметов из одного слота в другой.
    /// Фактически разделяет исходную стопку на две.
    /// </summary>
    /// <param name="sourceSlotIndex">Индекс исходного слота.</param>
    /// <param name="destinationSlotIndex">Индекс нового слота.</param>
    /// <param name="amount">Перемещаемое количество.</param>
    /// <returns></returns>
    public bool MoveItem(int sourceSlotIndex, int destinationSlotIndex, int amount)
    {
        if (sourceSlotIndex < 0 || sourceSlotIndex >= _inventorySize ||
            destinationSlotIndex < 0 || destinationSlotIndex >= _inventorySize)
        {
            Debug.LogError("Invalid slot index!");
            return false;
        }

        InventorySlotData sourceSlot = _slots[sourceSlotIndex];
        InventorySlotData destinationSlot = _slots[destinationSlotIndex];

        // destination пустой, просто перемещаем
        if (string.IsNullOrEmpty(destinationSlot.ItemId))
        {
            _slots[sourceSlotIndex].Amount -= amount;
            _slots[destinationSlotIndex] = new InventorySlotData(_slots[sourceSlotIndex].ItemId, amount); 
            return true;
        }
        // Destination содержит такой же предмет
        else if (sourceSlot.ItemId == destinationSlot.ItemId)
        {
            Item item = _itemCatalog.GetItem(sourceSlot.ItemId);
            // если стакается
            if (item != null && item.IsStackable)
            {
                int spaceInStack = _maxStackSize - destinationSlot.Amount;
                int amountToMove = Mathf.Min(amount, spaceInStack);

                destinationSlot.Amount += amountToMove;
                sourceSlot.Amount -= amountToMove;

                if (sourceSlot.Amount <= 0)
                {
                    _slots[sourceSlotIndex] = new InventorySlotData(); // Очищаем исходный слот
                    return true;
                }
                return false;
            }
            // если не стакается
            else
            {
                return false;
            }
        }
        // если в слоте другой предмет
        else
        {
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