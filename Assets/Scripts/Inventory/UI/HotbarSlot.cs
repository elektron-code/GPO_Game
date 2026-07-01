using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VContainer;

/// <summary>
/// Отображет информацию о текущем предмете в слоте хотбара.
/// </summary>
public class HotbarSlot : MonoBehaviour, IPointerClickHandler
{
    [Inject] private HotbarSelectionManager _hotbarSelectionManager;
    
    /// <summary>
    /// Изображение предмета в слоте.
    /// </summary>
    public Image ItemImage;

    /// <summary>
    /// Изображение селектора.
    /// </summary>
    public Image SelectorImage; 

    /// <summary>
    /// Ссылка на связанный слот инвентаря.
    /// </summary>
    public InventorySlot InventorySlot;

    /// <summary>
    /// Ссылка на текст количества предмета в слоте.
    /// </summary>
    public TextMeshProUGUI ItemCountText;

    /// <summary>
    /// Ссылка на спрайт жидкости.
    /// Используется только для отображения зелий.
    /// </summary>
    public Image LiquidImage;

    /// <summary>
    /// Индекс слота хотбара.
    /// </summary>
    public int SlotIndex;

    private void Start()
    {
        if (_hotbarSelectionManager.SelectedSlot != SlotIndex)
            SelectorImage.enabled = false;
    }
    
    /// <summary>
    /// Обновляет отображение слота хотбара.
    /// </summary>
    public void UpdateImage()
    {
        if (InventorySlot.ItemImage.sprite != null)
        {
            ItemImage.enabled = true;
            ItemImage.sprite = InventorySlot.ItemImage.sprite;

            if(InventorySlot.LiquidImage.enabled)
            {
                LiquidImage.enabled = true;
                LiquidImage.sprite = InventorySlot.LiquidImage.sprite;
                LiquidImage.color = InventorySlot.LiquidImage.color;
            }
            else
            {
                LiquidImage.enabled=false;
            }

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
            ItemCountText.enabled = false;
            LiquidImage.enabled = false;
        }
    }

     /// <summary>
     /// Управляет нажатием на слот (переключает выбранный).
     /// </summary>
     /// <param name="eventData"></param>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left) // ЛКМ
        {
            _hotbarSelectionManager.SelectSlot(SlotIndex);
        }
    }
}
