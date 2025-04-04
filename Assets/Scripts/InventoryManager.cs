using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using Unity.VisualScripting.Antlr3.Runtime;

public class InventoryManager : MonoBehaviour
{
    private bool _isOpened = false;

    private InputSystem_Actions _inputActions;

    [SerializeField] private GameObject _inventoryUI;

    public Transform InventoryPanel;

    public List<InventorySlot> Slots = new List<InventorySlot>();

    private void Start()
    {
        for (int i = 0; i < InventoryPanel.childCount; i++)
        {
            if (InventoryPanel.GetChild(i).GetComponent<InventorySlot>() != null)
            {
                Slots.Add(InventoryPanel.GetChild(i).GetComponent<InventorySlot>());
            }    
        }

       _inventoryUI.SetActive(false);
    }

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
        _inputActions.UI.ToggleInventory.performed += _ => ToggleInventory();
    }

    private void OnEnable()
    {
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }

    private void ToggleInventory()
    {
        _isOpened = !_isOpened;
        _inventoryUI.SetActive(_isOpened);
    }
}
