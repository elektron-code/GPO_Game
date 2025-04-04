using UnityEngine;

public class InventoryController : MonoBehaviour
{
    [SerializeField]
    private InventoryPage _inventoryUI;

    public int InventorySize = 20;

    private InputSystem_Actions _controls;

    private void Awake()
    {
        _controls = new InputSystem_Actions();

        // Название Action Map: "UI", название действия: "ToggleInventory"
        _controls.UI.ToggleInventory.performed += ctx => ToggleInventory();
    }

    private void OnEnable()
    {
        _controls.UI.Enable();
    }

    private void OnDisable()
    {
        _controls.UI.Disable();
    }

    private void Start()
    {
        _inventoryUI.InitializeInventoryUI(InventorySize);
    }

    /*
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (_inventoryUI.isActiveAndEnabled == false)
            {
                _inventoryUI.Show();
            }
            else
            {
                _inventoryUI.Hide();
            }
        }
    }
    */

    private void ToggleInventory()
    {
        if (_inventoryUI.isActiveAndEnabled == false)
        {
            _inventoryUI.Show();
        }
        else
        {
            _inventoryUI.Hide();
        }
    }
}
