using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryCursor : MonoBehaviour
{
    public static InventoryCursor Instance;

    public Image ItemImage;
    public TextMeshProUGUI ItemCountText;
    public CanvasGroup CanvasGroup;

    private string _currentItemId;
    private int _currentAmount;

    private void Awake()
    {
        Instance = this;
        CanvasGroup.alpha = 0f;
        CanvasGroup.blocksRaycasts = false; // Важно! Курсор не должен блокировать клики
    }

    private void Update()
    {
        // Следим за позицией курсора
        if (CanvasGroup.alpha > 0)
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
            CanvasGroup.alpha = 0f;
            return;
        }

        Item item = ItemController.Instance.GetItem(itemId);
        if (item != null)
        {
            ItemImage.sprite = Resources.Load<Sprite>(item.IconPath);
            ItemCountText.text = amount > 1 ? amount.ToString() : "";
            CanvasGroup.alpha = 1f;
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