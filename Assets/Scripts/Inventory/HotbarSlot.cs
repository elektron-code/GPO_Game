using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HotbarSlot : MonoBehaviour, IPointerClickHandler
{
    public Image ItemImage;

    public Image SelectorImage; 

    public InventorySlot InventorySlot;

    /// <summary>
    /// Ссылка на текст количества предмета в слоте.
    /// </summary>
    public TextMeshProUGUI ItemCountText;

    private void Start()
    {
        SelectorImage.enabled = false;
    }
    
    public void UpdateImage()
    {
        if (InventorySlot.ItemImage.sprite != null)
        {
            ItemImage.enabled = true;
            ItemImage.sprite = InventorySlot.ItemImage.sprite;

            if (InventorySlot.ItemCountText.enabled)
            {
                ItemCountText.enabled = true;
                ItemCountText.text = InventorySlot.ItemCountText.text;
                return;
            }
            ItemCountText.enabled = false;
        }
        else
        {
            ItemImage.sprite = null;
            ItemImage.enabled = false;
            ItemCountText.enabled = false; ;
        }
    }

    /// <summary>
    /// Очищает слот.
    /// </summary>
    public void ClearSlot()
    {
        ItemImage.sprite = null;
        ItemImage.enabled = false;
        ItemCountText.enabled = false; ;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left) // ЛКМ
        {
            SelectorImage.enabled = !SelectorImage.enabled;
        }
    }
}
