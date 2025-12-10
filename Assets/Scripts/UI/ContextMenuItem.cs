using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ContextMenuItem : MonoBehaviour, IPointerClickHandler
{
    private string _localItemId;
    private Image ItemImage;
    [SerializeField] public TextMeshProUGUI itemText;

    public void Awake()
    {
        ItemImage = GetComponent<Image>();

        if (ItemImage == null)
        {
            Debug.Log("ItemImage is NULL");
        }
    }

    public void SetName(string itemNameToSet)
    {
        itemText.text = itemNameToSet;
    }

    public void SetIcon(string iconPath)
    {
        ItemImage = Resources.Load<Image>(iconPath);
    }

    public void SetItemId(string itemId)
    {
        _localItemId = itemId;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        InventoryPotionSlot PSlot = GetComponentInParent<InventoryPotionSlot>();
        if (PSlot.gameObject.activeInHierarchy)
        {
            PSlot.gameObject.SetActive(true);
            PSlot.SetItem(_localItemId);
        }

        ContextMenuController contextMenu = GetComponentInParent<ContextMenuController>();
        contextMenu.CloseMenu();
    }
}
