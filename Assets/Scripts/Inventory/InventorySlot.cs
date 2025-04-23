using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image slotImage; // Спрайт слота (фон)
    public Image itemImage; // Спрайт предмета
    public TextMeshProUGUI itemCountText; // Текст количества (если стакается)
    public int slotIndex; // Индекс слота в инвентаре

    private Vector2 _originalScale; // Сохраняем изначальный размер
    public float ScaleFactor = 1.1f; // Коэффициент увеличения
    public bool IsDragging = false;

    void Start()
    {
        _originalScale = itemImage.transform.localScale; // Сохраняем изначальный размер при старте
    }

    /// <summary>
    /// Устанавливает в слот заданное количество предметов.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="amount"></param>
    public void SetItem(string itemId, int amount)
    {
        if (string.IsNullOrEmpty(itemId)) // Проверяем, пустой ли ID
        {
            ClearSlot();
            return;
        }

        Item item = ItemController.Instance.GetItem(itemId); // Получаем предмет из ItemController
        if (item != null)
        {
            itemImage.sprite = Resources.Load<Sprite>(item.IconPath);
            itemImage.enabled = true;
            if (item.IsStackable && amount > 1)
            {
                itemCountText.text = amount.ToString();
                itemCountText.enabled = true;
            }
            else
            {
                itemCountText.enabled = false;
            }
        }
        else
        {
            Debug.LogError($"Item with ID {itemId} not found!");
            ClearSlot(); // Очищаем слот, если предмет не найден
        }
    }

    /// <summary>
    /// Очищает слот.
    /// </summary>
    public void ClearSlot()
    {
        itemImage.sprite = null;
        itemImage.enabled = false;
        itemCountText.enabled = false; ;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(itemImage.sprite != null && !IsDragging)
        {
            itemImage.transform.localScale = _originalScale * ScaleFactor; // Увеличиваем размер
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(itemImage.sprite != null && !IsDragging)
        {
            itemImage.transform.localScale = _originalScale; // Возвращаем исходный размер
        }
    }
}