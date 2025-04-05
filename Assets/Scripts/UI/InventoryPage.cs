using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.UI;

public class InventoryPage : MonoBehaviour
{
    [SerializeField]
    private InventoryItem _itemPrefab;

    [SerializeField]
    private RectTransform _contentPanel;

    [SerializeField]
    private InventoryDescription _itemDescription;

    [SerializeField]
    private MouseFollower _mouseFollower;

    public Sprite Image;
    public int Quantity;
    public string Title;
    public string Description;

    List<InventoryItem> listOfUIItems = new List<InventoryItem>();

    private void Awake()
    {
        Hide();
        _mouseFollower.Toggle(false);
        _itemDescription.ResetDescription();
    }

    public void InitializeInventoryUI(int inventorysize)
    {
        for (int i = 0; i < inventorysize; i++)
        {
            InventoryItem uiItem = Instantiate(_itemPrefab, Vector3.zero, Quaternion.identity);
            uiItem.transform.SetParent(_contentPanel);
            listOfUIItems.Add(uiItem);

            uiItem.OnItemClicked += HandlItemSelection;
            uiItem.OnItemBeginDrag += HandlBeginDrag;
            uiItem.OnItemDroppedOn += HandleSwap;
            uiItem.OnItemEndDrag += HandleEndDrag;
            uiItem.OnRightMouseBtnClick += HandleShowItemActions;
        }
    }

    private void HandleShowItemActions(InventoryItem item)
    {
        
    }

    private void HandleEndDrag(InventoryItem item)
    {
        _mouseFollower.Toggle(false);
    }

    private void HandleSwap(InventoryItem item)
    {
       
    }

    private void HandlBeginDrag(InventoryItem item)
    {
        Debug.Log("Begin drag triggered");
        _mouseFollower.Toggle(true);
        _mouseFollower.SetData(Image, Quantity);
        _mouseFollower.transform.position = Input.mousePosition;
    }

    private void HandlItemSelection(InventoryItem item)
    {
        _itemDescription.SetDescription(Image, Title, Description);
        listOfUIItems[0].Select();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        _itemDescription.ResetDescription();
        listOfUIItems[0].SetData(Image, Quantity);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
