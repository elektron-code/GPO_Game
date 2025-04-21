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

}
