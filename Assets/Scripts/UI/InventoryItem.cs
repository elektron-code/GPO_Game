using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using Unity.VisualScripting;
using UnityEngine.EventSystems;

namespace Inventory.UI
{
    /// <summary>
    /// Описывает интерфейс инвентаря.
    /// </summary>
    public class InventoryItem : MonoBehaviour, IPointerClickHandler,
        IBeginDragHandler, IEndDragHandler, IDropHandler, IDragHandler
    {
        /// <summary>
        /// Иконка предмета.
        /// </summary>
        [SerializeField]
        private Image _itemImage;

        /// <summary>
        /// Количество предмета.
        /// </summary>
        [SerializeField]
        private TMP_Text _quantityTxt;

        /// <summary>
        /// Рамки для выбранного предмета.
        /// </summary>
        [SerializeField]
        private Image _borderImage;

        /// <summary>
        /// Показывает пустая ли клетка инвентаря.
        /// </summary>
        private bool _empty = true;

        /// <summary>
        /// Возвращает и задает иконку предмета.
        /// </summary>
        public Image ItemImage { get; set; }

        /// <summary>
        /// Возвращает и задает описание предмета.
        /// </summary>
        public TMP_Text QuantityTxt { get; set; }

        public void Awake()
        {
            ResetData();
            Deselect();
        }

        /// <summary>
        /// Сбрасывает данные.
        /// </summary>
        public void ResetData()
        {
            _itemImage.gameObject.SetActive(false);
            _empty = true;
        }

        /// <summary>
        /// Отключает рамки выбранного предмета.
        /// </summary>
        public void Deselect()
        {
            _borderImage.enabled = false;
        }

        /// <summary>
        /// Устанавливает данные.
        /// </summary>
        /// <param name="sprite">Спрайт.</param>
        /// <param name="quantity">Описание.</param>
        public void SetData(Sprite sprite, int quantity)
        {
            _itemImage.gameObject.SetActive(true);
            _itemImage.sprite = sprite;
            _quantityTxt.text = quantity + "";
            _empty = false;
        }

        /// <summary>
        /// Включает рамки выбранного предмета.
        /// </summary>
        public void Select()
        {
            _borderImage.enabled = true;
        }

        /// <summary>
        /// Обрабатывает щелчок мыши.
        /// </summary>
        /// <param name="pointerData"></param>
        public void OnPointerClick(PointerEventData pointerData)
        {
            if (pointerData.button == PointerEventData.InputButton.Right)
            {
                OnRightMouseBtnClick?.Invoke(this);
            }
            else
            {
                OnItemClicked?.Invoke(this);
            }
        }

        /// <summary>
        /// Начинает перемещение предмета.
        /// </summary>
        /// <param name="eventData"></param>
        public void OnBeginDrag(PointerEventData eventData)
        {
            Debug.Log("InventoryItem.OnBeginDrag called");
            if (_empty)
            {
                return;
            }
            OnItemBeginDrag?.Invoke(this);
        }

        /// <summary>
        /// Заканчивает перемещение предмета.
        /// </summary>
        /// <param name="eventData"></param>
        public void OnEndDrag(PointerEventData eventData)
        {
            OnItemEndDrag?.Invoke(this);
        }

        public void OnDrop(PointerEventData eventData)
        {
            Debug.Log("Drop detected on: " + gameObject.name);
            OnItemDroppedOn?.Invoke(this);
        }

        public void OnDrag(PointerEventData eventData)
        {

        }

        /// <summary>
        /// Возвращает и задает события клика по предмету, активации сбрасывания предмета в ячейку,
        /// начале перетаскивания предмета, конце перетаскивания предмета, клика ПКМ.
        /// </summary>
        public event Action<InventoryItem> OnItemClicked,
            OnItemDroppedOn, OnItemBeginDrag, OnItemEndDrag,
            OnRightMouseBtnClick;
    }
}