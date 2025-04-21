using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Inventory
{
    private List<InventorySlotData> _slots;
    private int _inventorySize;

    public List<InventorySlotData> Slots { get { return _slots; } }
    public int InventorySize { get { return _inventorySize; } }

    public Inventory(int size)
    {
        _inventorySize = size;
        _slots = new List<InventorySlotData>(size);
        for (int i = 0; i < size; i++)
        {
            _slots.Add(new InventorySlotData()); // Создаем пустые слоты
        }
    }

    // Добавить предмет в инвентарь
    public bool AddItem(Item item, int amount = 1)
    {
        if (item == null) return false;

        // Сначала ищем существующие стаки, если предмет стакающийся
        if (item.IsStackable)
        {
            foreach (var slot in _slots)
            {
                if (slot.Item != null && slot.Item.ID == item.ID && slot.Amount < 99) // Предполагаем максимальный размер стака = 99
                {
                    int spaceInStack = 99 - slot.Amount;
                    int amountToAdd = Mathf.Min(amount, spaceInStack);
                    slot.Amount += amountToAdd;
                    amount -= amountToAdd; // Уменьшаем количество, которое осталось добавить

                    if (amount <= 0)
                    {
                        return true; // Все добавили
                    }
                }
            }
        }

        // Если остались предметы для добавления, ищем пустые слоты
        for (int i = 0; i < _inventorySize; i++)
        {
            if (_slots[i].Item == null)
            {
                _slots[i].Item = item;
                _slots[i].Amount = amount;
                return true; // Добавили в пустой слот
            }
        }

        // Если нет свободных слотов или мест в стаках
        Debug.Log("No space in inventory!");
        return false;
    }

    // Удалить предмет из инвентаря
    public bool RemoveItem(string itemId, int amount = 1)
    {
        if (string.IsNullOrEmpty(itemId)) return false;

        for (int i = 0; i < _inventorySize; i++)
        {
            if (_slots[i].Item != null && _slots[i].Item.ID == itemId)
            {
                if (_slots[i].Amount > amount)
                {
                    _slots[i].Amount -= amount;
                    return true;
                }
                else
                {
                    amount -= _slots[i].Amount;
                    _slots[i].Item = null;
                    _slots[i].Amount = 0;
                    if (amount <= 0) return true; // Удалили все из слота и все, что нужно
                }
            }
        }

        return false; // Не нашли предмет или недостаточно
    }

    // Переместить предмет из одного слота в другой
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

        if (destinationSlot.Item == null)
        {
            // Destination пустой, просто перемещаем
            _slots[destinationSlotIndex] = sourceSlot;
            _slots[sourceSlotIndex] = new InventorySlotData(); // Очищаем исходный слот
        }
        else if (sourceSlot.Item.ID == destinationSlot.Item.ID && sourceSlot.Item.IsStackable)
        {
            // Destination содержит предмет того же типа и стакающийся
            int spaceInStack = 99 - destinationSlot.Amount; // Предполагаем максимальный размер стака = 99
            int amountToMove = Mathf.Min(sourceSlot.Amount, spaceInStack);

            destinationSlot.Amount += amountToMove;
            sourceSlot.Amount -= amountToMove;

            if (sourceSlot.Amount <= 0)
            {
                _slots[sourceSlotIndex] = new InventorySlotData(); // Очищаем исходный слот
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

    // Получить предмет из слота
    public Item GetItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= _inventorySize)
        {
            Debug.LogError("Invalid slot index!");
            return null;
        }

        return _slots[slotIndex].Item;
    }

    // Получить количество предмета в слоте
    public int GetItemCount(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= _inventorySize)
        {
            Debug.LogError("Invalid slot index!");
            return 0;
        }

        return _slots[slotIndex].Amount;
    }

    // Проверить, есть ли свободное место для предмета (хотя бы 1 пустой слот)
    public bool HasFreeSlot(Item item)
    {
        if (item == null) return false;

        if (item.IsStackable)
        {
            foreach (var slot in _slots)
            {
                if (slot.Item != null && slot.Item.ID == item.ID && slot.Amount < 99)
                {
                    return true;
                }
            }
        }

        return _slots.Any(slot => slot.Item == null);
    }
}