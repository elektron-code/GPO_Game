using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Inventory.UI;
using System.Linq;

namespace Inventory.Model
{
    /// <summary>
    /// Инвентарь.
    /// </summary>
    [CreateAssetMenu]
    public class InventorySO : ScriptableObject
    {
        /// <summary>
        /// Список ячеек инвентаря.
        /// </summary>
        [SerializeField]
        private List<InventoryItemStruct> _inventoryItems;

        /// <summary>
        /// Флаг, показывающий заполнен ли инвентарь.
        /// </summary>
        /// <returns></returns>
        private bool _isInventoryFull()
            => _inventoryItems.Where(item => item.IsEmpty).Any() == false;

        /// <summary>
        /// Возвращает и задает размер инвентаря.
        /// </summary>
        [field: SerializeField]
        public int Size { get; private set; } = 20;

        /// <summary>
        /// Возвращает и задает событие обновления инвентаря.
        /// </summary>
        public event Action<Dictionary<int, InventoryItemStruct>> OnInventoryUpdated;

        /// <summary>
        /// Добавляет предмет в первый свободный слот инвентаря.
        /// </summary>
        /// <param name="item">Предмет.</param>
        /// <param name="quantity">Количество предметов.</param>
        /// <returns></returns>
        private int AddItemToFirstFreeSlot(ItemSO item, int quantity)
        {
            InventoryItemStruct newItem = new InventoryItemStruct
            {
                Item = item,
                Quantity = quantity
            };

            for (int i = 0; i < _inventoryItems.Count; i++)
            {
                if (_inventoryItems[i].IsEmpty)
                {
                    _inventoryItems[i] = newItem;
                    return quantity;
                }
            }

            return 0;
        }

        /// <summary>
        /// Добавляет складываемый предмет в инвентарь.
        /// </summary>
        /// <param name="item">Предмет.</param>
        /// <param name="quantity">Количество предметов.</param>
        /// <returns></returns>
        private int AddStackableItem(ItemSO item, int quantity)
        {
            for (int i = 0; i < _inventoryItems.Count; i++)
            {
                if (_inventoryItems[i].IsEmpty)
                {
                    continue;
                }
                if (_inventoryItems[i].Item.ID == item.ID)
                {
                    int amountPossibleToTake =
                        _inventoryItems[i].Item.MaxStackSize - _inventoryItems[i].Quantity;

                    if (quantity > amountPossibleToTake)
                    {
                        _inventoryItems[i] = _inventoryItems[i].ChangeQuantity(
                            _inventoryItems[i].Item.MaxStackSize);
                        quantity -= amountPossibleToTake;
                    }
                    else
                    {
                        _inventoryItems[i] = _inventoryItems[i].ChangeQuantity(
                            _inventoryItems[i].Quantity + quantity);
                        InformAboutChange();
                        return 0;
                    }
                }
            }
            while (quantity > 0 && _isInventoryFull() == false)
            {
                int newQuantity = Mathf.Clamp(quantity, 0, item.MaxStackSize);
                quantity -= newQuantity;
                AddItemToFirstFreeSlot(item, newQuantity);
            }
            return quantity;
        }

        /// <summary>
        /// Сообщает об изменениях в инвентаре.
        /// </summary>
        private void InformAboutChange()
        {
            OnInventoryUpdated?.Invoke(GetCurrentInventoryState());
        }

        /// <summary>
        /// Инициализирует инвентарь.
        /// </summary>
        public void Initialize()
        {
            _inventoryItems = new List<InventoryItemStruct>();
            for (int i = 0; i < Size; i++)
            {
                _inventoryItems.Add(InventoryItemStruct.GetEmptyItem());
            }
        }

        /// <summary>
        /// Добавляет предмет в инвентарь.
        /// </summary>
        /// <param name="item">Предмет.</param>
        /// <param name="quantity">Количество предметов.</param>
        /// <returns></returns>
        public int AddItem(ItemSO item, int quantity)
        {
            if (item.IsStackable == false)
            {
                for (int i = 0; i < _inventoryItems.Count; i++)
                {
                    while (quantity > 0 && _isInventoryFull() == false)
                    {
                        quantity -= AddItemToFirstFreeSlot(item, 1);
                    }
                    InformAboutChange();
                    return quantity;
                }
            }
            quantity = AddStackableItem(item, quantity);
            InformAboutChange();
            return quantity;
        }

        /// <summary>
        /// Возвращает состояние инвентаря.
        /// </summary>
        /// <returns></returns>
        public Dictionary<int, InventoryItemStruct> GetCurrentInventoryState()
        {
            Dictionary<int, InventoryItemStruct> returnValue = new Dictionary<int, InventoryItemStruct>();
            for (int i = 0; i < _inventoryItems.Count; i++)
            {
                if (_inventoryItems[i].IsEmpty)
                {
                    continue;
                }
                returnValue[i] = _inventoryItems[i];
            }
            return returnValue;
        }

        /// <summary>
        /// Возвращает предмет по индексу.
        /// </summary>
        /// <param name="itemIndex"></param>
        /// <returns>предмет в _inventoryItems.</returns>
        public InventoryItemStruct GetItemAt(int itemIndex)
        {
            return _inventoryItems[itemIndex];
        }

        /// <summary>
        /// Добавляет предмет в инвентарь.
        /// </summary>
        /// <param name="item"></param>
        public void AddItem(InventoryItemStruct item)
        {
            AddItem(item.Item, item.Quantity);
        }

        /// <summary>
        /// Меняет предметы местами.
        /// </summary>
        /// <param name="itemIndex1">Индекс первого предмета.</param>
        /// <param name="itemIndex2">Индекс второго предмета.</param>
        public void SwapItems(int itemIndex1, int itemIndex2)
        {
            InventoryItemStruct item1 = _inventoryItems[itemIndex1];
            _inventoryItems[itemIndex1] = _inventoryItems[itemIndex2];
            _inventoryItems[itemIndex2] = item1;
            InformAboutChange();
        }
    }

    /// <summary>
    /// Хранит данные о предмете.
    /// </summary>
    [Serializable]
    public struct InventoryItemStruct
    {
        /// <summary>
        /// Количество товара.
        /// </summary>
        public int Quantity;

        /// <summary>
        /// Предмет.
        /// </summary>
        public ItemSO Item;

        /// <summary>
        /// Флаг, показывающий есть ли предмет в ячейке.
        /// </summary>
        public bool IsEmpty => Item == null;

        /// <summary>
        /// Изменяет количество предметов.
        /// </summary>
        /// <param name="newQuantity"></param>
        /// <returns></returns>
        public InventoryItemStruct ChangeQuantity(int newQuantity)
        {
            return new InventoryItemStruct
            {
                Item = null,
                Quantity = 0
            };
        }

        /// <summary>
        /// Возвращает пустой предмет.
        /// </summary>
        /// <returns></returns>
        public static InventoryItemStruct GetEmptyItem()
            => new InventoryItemStruct
            {
                Item = null,
                Quantity = 0
            };
    }
}


