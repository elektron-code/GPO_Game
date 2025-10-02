using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ContextMenuItem : MonoBehaviour
{
    private Image ItemImage;
    [SerializeField] public TextMeshProUGUI itemText;




    // public void OnPointerClick(PointerEventData eventData)
    // {
    //     // if (eventData.button == PointerEventData.InputButton.Left)
    //     // {
    //     //     Debug.Log("Родительский объект к контекстному меню: " 
    //     //         + contextMenuPanel.transform.parent.name);

    //     //     switch (contextMenuPanel.transform.parent.name)
    //     //     {
    //     //         case "BaseSlot":
    //     //             potionCraftController.SetBaseIngredient(GetItemStatus());
    //     //             break;
    //     //         case "IngredientSlot":
    //     //             potionCraftController.SetFirstIngredient(GetItemStatus());
    //     //             break;
    //     //         case "IngredientSlotAdd":
    //     //             potionCraftController.SetSecondIngredient(GetItemStatus());
    //     //             break;
    //     //     }


    //     //     Transform ingredientSlot = contextMenuPanel.transform.parent;
    //     //     ingredientSlot.GetComponent<CraftSlotController>()?.SetImageActive(true);

    //     //     potionCraftController.AllIngredientsCheck();
    //     //     contextMenu.CloseMenu();
    //     // }
    // }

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
}
