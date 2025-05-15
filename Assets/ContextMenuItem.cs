using UnityEngine;
using UnityEngine.EventSystems;

public class ContextMenuItem : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private string _status;
    public PotionCraftController potionCraftController;
    public RBContextMenuController contextMenu;

    public void OnPointerClick(PointerEventData eventData)
    {
        // set status


        potionCraftController.CheckAllIngredients();
        contextMenu.CloseMenu();
    }

    public void SetItemStatus(string statusToSet)
    {
        _status = statusToSet;
    }
}
