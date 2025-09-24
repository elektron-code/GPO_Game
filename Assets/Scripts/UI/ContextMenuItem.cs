using UnityEngine;
using UnityEngine.EventSystems;

public class ContextMenuItem : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private string _itemStatus;           // Например Water / Wood / etc.
    // [SerializeField] public IngredientType itemType;       // Сделать на более защищенное потом
    [SerializeField] public GameObject contextMenuPanel;   // ItemsContextMenu

    public PotionCraftController potionCraftController;
    public ContextMenuController contextMenu;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Debug.Log("Родительский объект к контекстному меню: " 
                + contextMenuPanel.transform.parent.name);

            switch (contextMenuPanel.transform.parent.name)
            {
                case "BaseSlot":
                    potionCraftController.SetBaseIngredient(GetItemStatus());
                    break;
                case "IngredientSlot":
                    potionCraftController.SetFirstIngredient(GetItemStatus());
                    break;
                case "IngredientSlotAdd":
                    potionCraftController.SetSecondIngredient(GetItemStatus());
                    break;
            }


            Transform ingredientSlot = contextMenuPanel.transform.parent;
            ingredientSlot.GetComponent<CraftSlotController>()?.SetImageActive(true);

            potionCraftController.AllIngredientsCheck();
            contextMenu.CloseMenu();
        }
    }

    public void SetItemStatus(string itemStatusToSet)
    {
        _itemStatus = itemStatusToSet;
    }

    public string GetItemStatus()
    {
        return _itemStatus;
    }
}
