using UnityEngine;
using VContainer;
using VContainer.Unity;

/// <summary>
/// Обрабатывает выбрасывание предметов из инвентаря.
/// </summary>
public class ItemDropHandler : MonoBehaviour
{
    [Inject] private IInventory _inventory;
    [Inject] private IInventoryCursor _cursor;
    [Inject] private InventoryUIManager _inventoryUIManager;
    [Inject] private IObjectResolver _container;

    [SerializeField] private GameObject _itemPrefab;

    /// <summary>
    /// Возвращает предмет с курсора обратно в инвентарь.
    /// Если места не хватило - выбрасывает.
    /// </summary>
    public void ReturnCursorItemToInventory()
    {
        if (!_cursor.HasItem()) return;

        string itemId = _cursor.GetItemId();
        int amount = _cursor.GetAmount();

        int added = _inventory.AddItem(itemId, amount);
        if (added > 0)
        {
            if (added == amount)
            {
                _cursor.ClearCursor();
            }
            else
            {
                DropItem(itemId, amount - added);
            }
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
        DropItem(itemId, amount);

        _cursor.ClearCursor();
    }

    private void DropItem(string itemId, int amount)
    {
        Transform playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (playerTransform != null && _itemPrefab != null)
        {
            GameObject droppedItemGO = _container.Instantiate(_itemPrefab, playerTransform.position, Quaternion.identity);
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
    }
}