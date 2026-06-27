using UnityEngine;
using VContainer;

/// <summary>
/// Управляет подбором предметов в мире.
/// </summary>
public class ItemCollector : MonoBehaviour
{
    [Inject] private IInventory _inventory;
    [Inject] private InventoryUIManager _inventoryUIManager;

    /// <summary>
    /// Добавляет предмет в инвентарь при коллизии. 
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Item"))
        {
            // Получаем компонент WorldItem
            WorldItem worldItem = other.GetComponent<WorldItem>();

            // Проверяем, прошло ли время задержки
            if (Time.time > worldItem.GetComponent<WorldItem>().SpawnTime + worldItem.PickupDelay)
            {
                // Пытаемся добавить предмет в инвентарь
                if (_inventory.AddItem(worldItem.ItemId, worldItem.Amount))
                {
                    // Если предмет добавлен в инвентарь, уничтожаем объект в мире
                    Destroy(other.gameObject);
                    _inventoryUIManager.UpdateHotbarSlots();
                }
                else
                {
                    // Если нет места в инвентаре, можно показать сообщение или сделать что-то еще
                    Debug.Log("Inventory is full!");
                }
            }
        }
    }
}