using UnityEngine;
using VContainer;
using TMPro;
using PrimeTween;
using UnityEngine.UI;

public class PickupPopup : MonoBehaviour
{
    [Inject] private IItemCatalog _catalog;

    [SerializeField] private TextMeshProUGUI _itemName;
    [SerializeField] private TextMeshProUGUI _itemAmount;
    [SerializeField] private Image _itemImage;

    public int Amount { get; set; }

    public Sequence AppearSequence { get; set; }
    public Sequence CurrentSequence { get; set; }

    public void SetItem(string itemId, int amount)
    {
        Item item = _catalog.GetItem(itemId);

        _itemName.text = item.Name;
        _itemAmount.text = amount.ToString();
        _itemImage.sprite = SpriteProvider.GetSprite(item.IconPath);

        Amount = amount;
    }

    public void UpdateAmount(int amount)
    {
        Amount += amount;
        _itemAmount.text = Amount.ToString();
    }
}
