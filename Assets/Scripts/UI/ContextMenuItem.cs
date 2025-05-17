using UnityEngine;
using UnityEngine.EventSystems;

public class ContextMenuItem : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private string _itemStatus;           // Например Water / Wood / etc.
    [SerializeField] private GameObject _contextMenuPanel; // ItemsContextMenu

    public PotionCraftController potionCraftController;
    public ContextMenuController contextMenu;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Debug.Log("Родительский объект к контекстному меню: " 
                + _contextMenuPanel.transform.parent.name);

            switch (_contextMenuPanel.transform.parent.name)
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

            _contextMenuPanel.transform.parent.gameObject.SetActive(true); // TODO: здесь заменять потом по спрайту
                                                                           // выбранного ингредиента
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
