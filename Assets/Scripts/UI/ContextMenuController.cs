using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

/// <summary>
/// Контроллер контекстного меню.
/// </summary>
public class ContextMenuController : MonoBehaviour, IPointerClickHandler, IPointerExitHandler
{
    [SerializeField] private GameObject _contextMenuPanel; // ItemsContextMenu
    [SerializeField] public InventoryController inventoryController;
    [SerializeField] private List<Item> ContextMenuContentList = new List<Item>();
    [SerializeField] private GameObject ContextMenuItemPrefab;
    [SerializeField] private Transform Content;

    /// <summary>
    /// Добавляет меню как дочерний объект.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerClick(PointerEventData eventData)
    {
        CloseMenu();
        if (eventData.button == PointerEventData.InputButton.Right && _contextMenuPanel.activeSelf == false)
        {
            UpdateItemMenu();


            _contextMenuPanel.transform.position = eventData.position;
            _contextMenuPanel.SetActive(true);
            transform.SetAsLastSibling();
            _contextMenuPanel.transform.SetParent(transform);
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

        ContextMenuContentList = inventoryController.CheckItemType(ItemType.Ingredient); // получаем список объектов типа предмет
        foreach (Item foundItem in ContextMenuContentList)
        {
            AddItemInMenu(foundItem);
        }
    }


    
    // TODO функуия чтобы обнулить список
}