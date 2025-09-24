using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CraftSlotController : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] public Image slotSprite;
    // [SerializeField] public IngredientType slotType;
    [SerializeField] public PotionCraftController potionCraftController;


    /// Часть кода, которая отбирает для списка в контекстном меню предметы
    public void OnPointerEnter(PointerEventData eventData)
    {
        foreach (GameObject item in potionCraftController.contextMenuItemList)
        {
            ContextMenuItem contextMenuItem = item.GetComponent<ContextMenuItem>();
            //Debug.Log($"Имя: {item.name}\nТип: {contextMenuItem.itemType}");

            // if (contextMenuItem.itemType != slotType)
            // {
            //     item.SetActive(false);
            // }
            // else
            // {
            //     item.SetActive(true);
            // }
        }

    }

    public void SetImageActive(bool isActive)
    {
        if (slotSprite != null)
            slotSprite.gameObject.SetActive(isActive);
    }
}   
