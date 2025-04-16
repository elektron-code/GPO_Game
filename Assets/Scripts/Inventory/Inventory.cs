using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public int InventorySize = 20; // Размер инвентаря (количество ячеек)
    public List<Item> Items = new List<Item>(); // Список предметов в инвентаре

    private void Awake()
    {
        Items = new List<Item>(InventorySize);
        for (int i = 0; i < InventorySize; i++)
        {
            Items.Add(null);
        }
    }

    /// <summary>
    /// Добавляет предмет в инвентарь.
    /// Добавление происходит в первую свободную ячейку.
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    public bool AddItem(Item item)
    {
        for (int i = 0; i < InventorySize; i++)
        {
            if (Items[i] == null)
            {
                Items[i] = item;
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Добавление предмета в ячейку по индексу.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public bool AddItemAtIndex(Item item, int index)
    {
        if (Items[index] == null)
        {
            Items[index] = item;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Выполняет удаление предмета из инвентаря.
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public bool RemoveItemAtIndex(int index)
    {
        if (Items[index] != null)
        {
            Items[index] = null;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Переставляет 2 предмета местами.
    /// </summary>
    /// <param name="firstIndex"></param>
    /// <param name="secondIndex"></param>
    /// <returns></returns>
    public bool SwapItems(int firstIndex, int secondIndex)
    {
        if (Items[firstIndex] != null && Items[secondIndex] != null)
        {
            Item tempItem = Items[firstIndex];
            Items[firstIndex] = Items[secondIndex];
            Items[secondIndex] = tempItem;
            return true;
        }
        return false;
    }
}