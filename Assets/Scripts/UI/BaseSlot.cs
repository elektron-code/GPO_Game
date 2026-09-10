using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class BaseSlot : MonoBehaviour
{
    [SerializeField] private protected Image _itemImage;
    [SerializeField] private protected TextMeshProUGUI _countText;

    private protected Item _item;

    /// <summary>
    /// Устанавливает в слот заданное количество предметов.
    /// </summary>
    /// <param name="itemToSet"></param>
    /// <param name="amount"></param>
    public void SetItem(Item item, int amount)
    {
        if (item == null)
        {
            ClearSlot();
            return;
        }

        _item = item;

        _itemImage.sprite = SpriteProvider.GetSprite(item.IconPath);
        _itemImage.enabled = true;

        if (item.IsStackable && amount > 1)
        {
            _countText.text = amount.ToString();
            _countText.enabled = true;
        }
        else
        {
            _countText.enabled = false;
        }
    }

    /// <summary>
    /// Очищает слот.
    /// </summary>
    public void ClearSlot()
    {
        _item = null;
        _itemImage.sprite = null;
        _itemImage.enabled = false;
        _countText.enabled = false;
    }
}
