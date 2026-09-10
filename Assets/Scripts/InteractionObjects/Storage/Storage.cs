using UnityEngine;
using VContainer;

public class Storage : MonoBehaviour, IInteractable
{
    [Inject] private IItemCatalog _catalog;
    [Inject] private StorageUIManager _uiManager;

    [SerializeField] private int _size = 20;

    private StorageInventory _inventory; 
    public int Size => _size;

    public StorageInventory Inventory => _inventory;

    private void Awake()
    {
        _inventory = new StorageInventory(_size, _catalog);
    }

    public void Interact()
    {
        if (!CanInteract()) return;

        _uiManager.OpenStorage(this);
    }

    public void StopInteract()
    {
        if (CanInteract()) return;

        _uiManager.CloseStorage();
    }

    public bool CanInteract()
    {
        if (_uiManager.IsOpen) return false;

        return true;
    }
}
