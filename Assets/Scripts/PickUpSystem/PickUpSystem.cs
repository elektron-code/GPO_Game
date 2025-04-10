using Inventory.Model;
using UnityEngine;

/// <summary>
/// Ситсема поднятия предмета.
/// </summary>
public class PickUpSystem : MonoBehaviour
{
    /// <summary>
    /// Данные инвентаря.
    /// </summary>
    [SerializeField]
    private InventorySO _inventoryData;

    /// <summary>
    /// Описывает триггер поднятия предмета.
    /// </summary>
    /// <param name="collision"></param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Item2 item = collision.GetComponent<Item2>();
        if (item != null)
        {
            int reminder = _inventoryData.AddItem(item.InventoryItem, item.Quantity);
            if (reminder == 0)
            {
                item.DestroyItem();
            }
            else
            {
                item.Quantity = reminder;
            }
        }
    }
}
