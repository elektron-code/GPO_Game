using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Управляет привязанным к курсору предметом.
/// </summary>
public class InventoryCursor : MonoBehaviour
{
    /// <summary>
    /// Id прикреплённого к курсору предмета.
    /// </summary>
    private string _currentItemId;

    /// <summary>
    /// 
    /// </summary>
    private int _currentAmount;

    /// <summary>
    /// Ссылка на сомпонент <see cref="CanvasGroup"/> для управления видимостью.
    /// </summary>
    private CanvasGroup _canvasGroup;

    /// <summary>
    /// 
    /// </summary>
    public static InventoryCursor Instance;

    /// <summary>
    /// 
    /// </summary>
    public Image ItemImage;

    /// <summary>
    /// 
    /// </summary>
    public TextMeshProUGUI ItemCountText;
    
    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        Instance = this;
        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = false; // Важно! Курсор не должен блокировать клики
    }

    private void Update()
    {
        // Следим за позицией курсора
        if (_canvasGroup.alpha > 0)
        {
            transform.position = Input.mousePosition;
        }
    }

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
        if (item != null)
        {
            ItemImage.sprite = Resources.Load<Sprite>(item.IconPath);
            ItemCountText.text = amount > 1 ? amount.ToString() : "";
            _canvasGroup.alpha = 1f;
        }
    }

    public void ClearCursor()
    {
        SetCursorItem(null, 0);
    }

    public bool HasItem()
    {
        return !string.IsNullOrEmpty(_currentItemId) && _currentAmount > 0;
    }

    public string GetItemId() => _currentItemId;
    public int GetAmount() => _currentAmount;
}