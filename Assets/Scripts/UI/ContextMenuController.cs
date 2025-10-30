using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEditor;

/// <summary>
/// Контроллер контекстного меню.
/// </summary>
public class ContextMenuController : MonoBehaviour, IPointerClickHandler, IPointerExitHandler
{
    [SerializeField] private GameObject _contextMenuPanel; // ItemsContextMenu
    [SerializeField] public InventoryController inventoryController;  // доступ к инвентарю
    [SerializeField] private List<Item> ContextMenuContentList = new List<Item>();
    [SerializeField] private GameObject ContextMenuItemPrefab;
    [SerializeField] private Transform Content;

    public void Start()
    {
        CloseMenu();
    }

    /// <summary>
    /// Добавляет меню как дочерний объект.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && _contextMenuPanel.activeSelf == false)
        {
            UpdateItemMenu();


            _contextMenuPanel.transform.position = eventData.position;
            _contextMenuPanel.SetActive(true);
            transform.SetAsLastSibling();
            _contextMenuPanel.transform.SetParent(transform);
        }
        else if (eventData.button == PointerEventData.InputButton.Right && _contextMenuPanel.activeSelf == false)
        {
            ClearItemInSlot();
        }
    }


    /// <summary>
    /// Убирает контекстное меню при покидании курсором мыши области предмета.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerExit(PointerEventData eventData)
    {
        CloseMenu();
    }

    /// <summary>
    /// Закрывает контекстное меню.
    /// </summary>
    public void CloseMenu()
    {
        _contextMenuPanel.SetActive(false);
    }

    public void AddItemInMenu(Item item)
    {
        GameObject menuItem = Instantiate(ContextMenuItemPrefab, Content);
        ContextMenuItem menuItemController = menuItem.GetComponent<ContextMenuItem>();
        menuItemController.SetName(item.Name);
        menuItemController.SetIcon(item.IconPath);
        menuItemController.SetItemId(item.ID);
    }
    
    public void DeleteItemInMenu(GameObject gameObject)
    {
        Destroy(gameObject);
    }

    public void UpdateItemMenu()
    {
        foreach (Transform child in Content) // обнуление списка
        {
            DeleteItemInMenu(child.gameObject);
        }

        // получаем список объектов типа ингредиент из инвентаря
        ContextMenuContentList = inventoryController.CheckItemType(ItemType.Ingredient); 
        foreach (Item foundItem in ContextMenuContentList)
        {
            AddItemInMenu(foundItem);
        }
    }

    public void ClearItemInSlot()
    {
        InventoryPotionSlot PotionSlot = GetComponent<InventoryPotionSlot>();
        PotionSlot.ClearSlot();
    }
}