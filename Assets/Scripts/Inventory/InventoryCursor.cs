using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Управляет привязанным к курсору предметом.
/// </summary>
public class InventoryCursor : MonoBehaviour
{
    /// <summary>
    /// Id привязанного к курсору предмета.
    /// </summary>
    private string _currentItemId;

    /// <summary>
    /// Количество привязанного к курсору предметаю
    /// </summary>
    private int _currentAmount;

    /// <summary>
    /// Ссылка на сомпонент <see cref="CanvasGroup"/> для управления видимостью.
    /// </summary>
    private CanvasGroup _canvasGroup;

    /// <summary>
    /// Глобальная точка доступа к объекту <see cref="InventoryCursor"/>.
    /// </summary>
    public static InventoryCursor Instance;

    /// <summary>
    /// Изображение перетаскиваемого предмета.
    /// </summary>
    public Image ItemImage;
    
    /// <summary>
    /// Изображение перетаскиваемого предмета.
    /// </summary>
    public Image LiquidImage;

    /// <summary>
    /// Ссылка на текст количества перетаскиваемого предмета.
    /// </summary>
    public TextMeshProUGUI ItemCountText;

    /// <summary>
    /// Возвращает Id перетаскиваемого предмета.
    /// </summary>
    /// <returns></returns>
    public string GetItemId() => _currentItemId;
    
    /// <summary>
    /// Возвращает количество перетаскиваемого предмета.
    /// </summary>
    /// <returns></returns>
    public int GetAmount() => _currentAmount;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        Instance = this;
        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = false; // Важно! Курсор не должен блокировать клики
    }

    private void Start()
    {
        gameObject.SetActive(true);
    }

    private void Update()
    {
        // Следим за позицией курсора
        if (_canvasGroup.alpha > 0)
        {
            transform.position = Input.mousePosition;
        }
    }

    /// <summary>
    /// Прикрепляет предмет к курсору.
    /// </summary>
    /// <param name="itemId">Id перетаскиваемого предмета.</param>
    /// <param name="amount">Количество перетаскиваемого предмета.</param>
    public void SetCursorItem(string itemId, int amount)
    {
        _currentItemId = itemId;
        _currentAmount = amount;

        if (string.IsNullOrEmpty(itemId))
        {
            _canvasGroup.alpha = 0f;
            return;
        }

        Item item = ItemController.Instance.GetItem(itemId);
        // Если это зелье - настраиваем цвет жидкости
        if (item is Potion potion)
        {
            // Показываем жидкость и красим её в цвет зелья
            LiquidImage.enabled = true;
            LiquidImage.sprite = Resources.Load<Sprite>("Sprites/Icons/Items/Potions/Liquid");
            LiquidImage.color = potion.GetPotionColor;
        }
        else
        {
            // Для не-зелий (ингредиентов) прячем жидкость
            LiquidImage.enabled = false;
        }
        if (item != null)
        {
            ItemImage.sprite = Resources.Load<Sprite>(item.IconPath);
            ItemCountText.text = amount > 1 ? amount.ToString() : "";
            _canvasGroup.alpha = 1f;
        }

        TooltipController.Instance.HideTooltip();
    }

    /// <summary>
    /// Открепляет предмет от курсора.
    /// </summary>
    public void ClearCursor()
    {
        SetCursorItem(null, 0);
    }

    /// <summary>
    /// Фалг наличия прикреплённого предмета.
    /// </summary>
    /// <returns></returns>
    public bool HasItem()
    {
        return !string.IsNullOrEmpty(_currentItemId) && _currentAmount > 0;
    }

}