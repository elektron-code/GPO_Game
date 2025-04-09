using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.UI;

namespace Inventory.UI
{
    /// <summary>
    /// Описывает интерфейс инвентаря.
    /// </summary>
    public class InventoryPage : MonoBehaviour
    {
        /// <summary>
        /// Префаб предмета инвентаря.
        /// </summary>
        [SerializeField]
        private InventoryItem _inventoryItemUIPrefab;

        /// <summary>
        /// Панель со слотами инвентаря.
        /// </summary>
        [SerializeField]
        private RectTransform _contentPanel;

        /// <summary>
        /// Панель с описанием предмета.
        /// </summary>
        [SerializeField]
        private InventoryDescription _inventoryItemUIDescription;

        /// <summary>
        /// Следователь за мышкой.
        /// </summary>
        [SerializeField]
        private MouseFollower _mouseFollower;

        /// <summary>
        /// Индекс текущего перетаскиваемого предмета.
        /// </summary>
        private int _currentlyDraggedItemIndex = -1;

        /// <summary>
        /// Список, хранящий внешний вид предметов в ячейках.
        /// </summary>
        List<InventoryItem> listOfUIItems = new List<InventoryItem>();

        /// <summary>
        /// Возвращает и задает 
        /// события для описания предметов, действий с предметами, начала перетаскивания.
        /// </summary>
        public event Action<int> OnDescriptionRequested,
            OnItemActionRequested,
            OnStartDragging;

        /// <summary>
        /// Возвращает и задает событие смены предметов в ячейках.
        /// </summary>
        public event Action<int, int> OnSwapItems;

        private void Awake()
        {
            Hide();
            _mouseFollower.Toggle(false);
            _inventoryItemUIDescription.ResetDescription();
        }

        /// <summary>
        /// Инициализация интерфейса инвентаря.
        /// </summary>
        /// <param name="inventorysize"></param>
        public void InitializeInventoryUI(int inventorysize)
        {
            for (int i = 0; i < inventorysize; i++)
            {
                InventoryItem uiItem = Instantiate(_inventoryItemUIPrefab, Vector3.zero, Quaternion.identity);
                uiItem.transform.SetParent(_contentPanel);
                listOfUIItems.Add(uiItem);

                uiItem.OnItemClicked += HandleItemSelection;
                uiItem.OnItemBeginDrag += HandlBeginDrag;
                uiItem.OnItemDroppedOn += HandleSwap;
                uiItem.OnItemEndDrag += HandleEndDrag;
                uiItem.OnRightMouseBtnClick += HandleShowItemActions;
            }
        }

        /// <summary>
        /// Обновляет данные для внешнего вида предметов.
        /// </summary>
        /// <param name="itemIndex"></param>
        /// <param name="itemImage"></param>
        /// <param name="itemQuantity"></param>
        public void UpdateData(int itemIndex, Sprite itemImage, int itemQuantity)
        {
            if (listOfUIItems.Count > itemIndex)
            {
                listOfUIItems[itemIndex].SetData(itemImage, itemQuantity);
            }
        }

        /// <summary>
        /// Создает перетаскиваемый предмет.
        /// </summary>
        /// <param name="sprite">Спрайт предмета.</param>
        /// <param name="quantity">Количество предмета.</param>
        public void CreateDraggedItem(Sprite sprite, int quantity)
        {
            _mouseFollower.Toggle(true);
            _mouseFollower.SetData(sprite, quantity);
        }

        /// <summary>
        /// Обрабатывает действия с отображаемыми предметами.
        /// </summary>
        /// <param name="inventoryItemUI">Отображаемый предмет.</param>
        private void HandleShowItemActions(InventoryItem inventoryItemUI)
        {

        }

        /// <summary>
        /// Заканчиваает перемещение.
        /// </summary>
        /// <param name="inventoryItemUI"></param>
        private void HandleEndDrag(InventoryItem inventoryItemUI)
        {
            ResetDraggedItem();
        }

        /// <summary>
        /// Меняет местами предметы.
        /// </summary>
        /// <param name="inventoryItemUI"></param>
        private void HandleSwap(InventoryItem inventoryItemUI)
        {
            int index = listOfUIItems.IndexOf(inventoryItemUI);
            if (index == -1)
            {
                return;
            }

            OnSwapItems?.Invoke(_currentlyDraggedItemIndex, index);
            HandleItemSelection(inventoryItemUI);
        }

        /// <summary>
        /// Сбрасывает перетаскиваемый предмет.
        /// </summary>
        private void ResetDraggedItem()
        {
            _mouseFollower.Toggle(false);
            _currentlyDraggedItemIndex = -1;
        }

        /// <summary>
        /// Начинает перетаскивание предмета.
        /// </summary>
        /// <param name="inventoryItemUI">Перетаскиваемый предмет.</param>
        private void HandlBeginDrag(InventoryItem inventoryItemUI)
        {
            int index = listOfUIItems.IndexOf(inventoryItemUI);
            if (index == -1)
            {
                return;
            }

            _currentlyDraggedItemIndex = index;

            HandleItemSelection(inventoryItemUI);
            OnStartDragging?.Invoke(index);
        }

        /// <summary>
        /// Обробатывает выбор предмета в инветаре.
        /// </summary>
        /// <param name="inventoryItemUI"></param>
        private void HandleItemSelection(InventoryItem inventoryItemUI)
        {
            int index = listOfUIItems.IndexOf(inventoryItemUI);
            if (index == -1)
            {
                return;
            }
            OnDescriptionRequested?.Invoke(index);
        }

        /// <summary>
        /// Отображает выбранный предмет.
        /// </summary>
        public void Show()
        {
            gameObject.SetActive(true);
            ResetSelection();
        }

        /// <summary>
        /// Сбрасывает выбранный предмет.
        /// </summary>
        public void ResetSelection()
        {
            _inventoryItemUIDescription.ResetDescription();
            DeselectAllItems();
        }

        /// <summary>
        /// Отменяет выбор всех элементов.
        /// </summary>
        private void DeselectAllItems()
        {
            foreach (InventoryItem item in listOfUIItems)
            {
                item.Deselect();
            }
        }

        /// <summary>
        /// Скрывает перетаскиваемый предмет.
        /// </summary>
        public void Hide()
        {
            gameObject.SetActive(false);
            ResetDraggedItem();
        }

        /// <summary>
        /// Обновляет описание.
        /// </summary>
        /// <param name="itemIndex">Индекс предмета.</param>
        /// <param name="itemImage">Картинка предмета.</param>
        /// <param name="name">Название.</param>
        /// <param name="description">Описание.</param>
        internal void UpdateDescription(int itemIndex, Sprite itemImage, string name, string description)
        {
            _inventoryItemUIDescription.SetDescription(itemImage, name, description);
            DeselectAllItems();
            listOfUIItems[itemIndex].Select();
        }

        /// <summary>
        /// Сбрасывает все предметы.
        /// </summary>
        internal void ResetAllItems()
        {
            foreach (var item in listOfUIItems)
            {
                item.ResetData();
                item.Select();
            }
        }
    }
}