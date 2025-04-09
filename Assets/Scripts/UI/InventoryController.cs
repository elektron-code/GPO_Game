using Inventory.Model;
using Inventory.UI;
using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Inventory
{
    /// <summary>
    /// Управление инвентарем.
    /// </summary>
    public class InventoryController : MonoBehaviour
    {
        /// <summary>
        /// Интерфейс инвентаря.
        /// </summary>
        [SerializeField]
        private InventoryPage _inventoryUI;

        /// <summary>
        /// Данные инвентаря.
        /// </summary>
        [SerializeField]
        private InventorySO _inventoryData;

        /// <summary>
        /// Управление видимостью инвентаря.
        /// </summary>
        private InputSystem_Actions _controls;

        /// <summary>
        /// Предметы,хранящиеся в инвентаре.
        /// </summary>
        public List<InventoryItemStruct> initialItems = new List<InventoryItemStruct>();

        private void Awake()
        {
            _controls = new InputSystem_Actions();

            // Подписка на событие скрытия и открытия инвениаря.
            _controls.UI.ToggleInventory.performed += ctx => ToggleInventory();
        }

        /// <summary>
        /// Открывает инвентарь.
        /// </summary>
        private void OnEnable()
        {
            _controls.UI.Enable();
        }

        /// <summary>
        /// Закрывает инвентарь.
        /// </summary>
        private void OnDisable()
        {
            _controls.UI.Disable();
        }

        private void Start()
        {
            PrepareUI();
            PrepareInventoryData();
        }

        /// <summary>
        /// Подготовливает данные инвентаря при запуске игры.
        /// </summary>
        private void PrepareInventoryData()
        {
            _inventoryData.Initialize();
            _inventoryData.OnInventoryUpdated += UpdateInventoryUI;
            foreach (InventoryItemStruct item in initialItems)
            {
                if (item.IsEmpty)
                {
                    continue;
                }
                _inventoryData.AddItem(item);
            }
        }

        /// <summary>
        /// Обновляет данные интерфейса инвентаря.
        /// </summary>
        /// <param name="inventoryState"></param>
        private void UpdateInventoryUI(Dictionary<int, InventoryItemStruct> inventoryState)
        {
            _inventoryUI.ResetAllItems();
            foreach (var item in inventoryState)
            {
                _inventoryUI.UpdateData(item.Key, item.Value.Item.ItemImage,
                    item.Value.Quantity);
            }
        }

        /// <summary>
        /// Подготавливает интерфейс инвентаря при запуске.
        /// </summary>
        private void PrepareUI()
        {
            _inventoryUI.InitializeInventoryUI(_inventoryData.Size);
            _inventoryUI.OnDescriptionRequested += HandleDescriptionRequest;
            _inventoryUI.OnSwapItems += HandleSwapItems;
            _inventoryUI.OnStartDragging += HandleDragging;
            _inventoryUI.OnItemActionRequested += HandleItemActionRequest;
        }
        
        /// <summary>
        /// Обрабатывает запрос на дейстиве с элементом.
        /// </summary>
        /// <param name="itemIndex">Индекс элемента.</param>
        private void HandleItemActionRequest(int itemIndex)
        {

        }

        /// <summary>
        /// Создает перетаскиваемый предмет инвентаря.
        /// </summary>
        /// <param name="itemIndex"></param>
        private void HandleDragging(int itemIndex)
        {
            InventoryItemStruct inventoryItem = _inventoryData.GetItemAt(itemIndex);
            if (inventoryItem.IsEmpty)
            {
                return;
            }
            _inventoryUI.CreateDraggedItem(inventoryItem.Item.ItemImage, inventoryItem.Quantity);
        }

        /// <summary>
        /// Обрабатывает перетаскивание предметов в инвентаре.
        /// </summary>
        /// <param name="itemIndex1">Индекс первого предмета.</param>
        /// <param name="itemIndex2">Индекс второго предмета.</param>
        private void HandleSwapItems(int itemIndex1, int itemIndex2)
        {
            _inventoryData.SwapItems(itemIndex1, itemIndex2);
        }

        /// <summary>
        /// Обрабатывает запрос на описание для предмета.
        /// </summary>
        /// <param name="itemIndex"></param>
        private void HandleDescriptionRequest(int itemIndex)
        {
            InventoryItemStruct inventoryItem = _inventoryData.GetItemAt(itemIndex);
            if (inventoryItem.IsEmpty)
            {
                _inventoryUI.ResetSelection();
                return;
            }
            ItemSO item = inventoryItem.Item;
            _inventoryUI.UpdateDescription(itemIndex, item.ItemImage, item.Name, item.Description);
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

        /// <summary>
        /// Переключает инвентарь.
        /// </summary>
        private void ToggleInventory()
        {
            if (_inventoryUI.isActiveAndEnabled == false)
            {
                _inventoryUI.Show();
                foreach (var item in _inventoryData.GetCurrentInventoryState())
                {
                    _inventoryUI.UpdateData(item.Key,
                        item.Value.Item.ItemImage,
                        item.Value.Quantity);
                }
            }
            else
            {
                _inventoryUI.Hide();
            }
        }
    }
}