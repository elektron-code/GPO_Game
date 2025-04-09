using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Inventory.UI
{
    /// <summary>
    /// Хранит данные для панели описания предмета.
    /// </summary>
    public class InventoryDescription : MonoBehaviour
    {
        /// <summary>
        /// Изображение предмета.
        /// </summary>
        [SerializeField]
        private Image _itemImage;

        /// <summary>
        /// Название предмета.
        /// </summary>
        [SerializeField]
        private TMP_Text _title;

        /// <summary>
        /// Описание предмета.
        /// </summary>
        [SerializeField]
        private TMP_Text _description;

        public void Awake()
        {
            ResetDescription();
        }

        /// <summary>
        /// Сбрасывает описание.
        /// </summary>
        public void ResetDescription()
        {
            _itemImage.gameObject.SetActive(false);
            _title.text = "";
            _description.text = "";
        }

        /// <summary>
        /// Устанавливает описание.
        /// </summary>
        /// <param name="sprite">Спрайт.</param>
        /// <param name="itemName">Название.</param>
        /// <param name="itemDescription">Описание.</param>
        public void SetDescription(Sprite sprite, string itemName,
            string itemDescription)
        {
            _itemImage.gameObject.SetActive(true);
            _itemImage.sprite = sprite;
            _title.text = itemName;
            _description.text = itemDescription;
        }
    }
}