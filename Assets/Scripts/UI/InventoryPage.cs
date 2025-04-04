using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class InventoryPage : MonoBehaviour
{
    [SerializeField]
    private InventoryItem _itemPrefab;

    [SerializeField]
    private RectTransform _contentPanel;

    List<InventoryItem> listOfUIItems = new List<InventoryItem>();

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
        
    }

    private void HandleSwap(InventoryItem item)
    {
       
    }

    private void HandlBeginDrag(InventoryItem item)
    {
        
    }

    private void HandlItemSelection(InventoryItem item)
    {
        Debug.Log(item.name);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
