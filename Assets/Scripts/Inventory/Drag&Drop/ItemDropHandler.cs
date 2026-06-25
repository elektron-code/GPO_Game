using UnityEngine;
using VContainer;

/// <summary>
/// Обрабатывает выбрасывание предметов из инвентаря.
/// </summary>
public class ItemDropHandler : MonoBehaviour
{
    [Inject] private IInventory _inventory;
    [Inject] private IInventoryCursor _cursor;
    [Inject] private InventoryUIManager _inventoryUIManager;

    [SerializeField] private GameObject _itemPrefab;

    /// <summary>
    /// Возвращает предмет с курсора обратно в инвентарь.
    /// </summary>
    public void ReturnCursorItemToInventory()
    {
        if (!_cursor.HasItem()) return;

        string itemId = _cursor.GetItemId();
        int amount = _cursor.GetAmount();

        if (_inventory.AddItem(itemId, amount))
        {
            Debug.Log($"Item {itemId} x{amount} returned to inventory");
            _cursor.ClearCursor();
        }
        else
        {
            DropCursorItem();
        }

        _inventoryUIManager.UpdateAllSlots();
    }

    /// <summary>
    /// Выбрасывает предмет с курсора в мир.
    /// </summary>
    public void DropCursorItem()
    {
        if (!_cursor.HasItem()) return;

        string itemId = _cursor.GetItemId();
        int amount = _cursor.GetAmount();

        Transform playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (playerTransform != null && _itemPrefab != null)
        {
            GameObject droppedItemGO = Instantiate(_itemPrefab, playerTransform.position, Quaternion.identity);
            WorldItem worldItem = droppedItemGO.GetComponent<WorldItem>();

            if (worldItem != null)
            {
                worldItem.SetItem(itemId, amount);

                Rigidbody2D rb = droppedItemGO.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    Vector3 throwDirection = (playerTransform.forward + Vector3.right * 0.5f).normalized;
                    rb.AddForce(throwDirection * 5f, ForceMode2D.Impulse);
                }
            }
        }

        _cursor.ClearCursor();
    }
}