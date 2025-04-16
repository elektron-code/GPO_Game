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
}