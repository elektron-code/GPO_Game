using Unity.VisualScripting;
using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    private InventoryController _inventoryController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _inventoryController = FindFirstObjectByType<InventoryController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            Item item = collision.GetComponent<Item>();
            if (item != null)
            {
                bool itemAdded = _inventoryController.AddItem(collision.GetComponent<Item>());

                if (itemAdded)
                {
                    Destroy(collision.gameObject);
                }
            }
        }
    }
}
