using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HotbarSlot : MonoBehaviour, IPointerClickHandler
{
    public Image ItemImage;

    public Image SlotImage;

    public Image SelectorImage; 

    public InventorySlot InventorySlot;

    private void Start()
    {
        SelectorImage.enabled = false;
    }
    
    public void UpdateImage()
    {
        ItemImage.sprite = InventorySlot.ItemImage.sprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        SelectorImage.enabled = !SelectorImage.enabled;
    }
}
