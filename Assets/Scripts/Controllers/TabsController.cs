using UnityEngine;
using UnityEngine.UI;

public class TabsController : MonoBehaviour
{
    /// <summary>
    /// Массив вкладок меню.
    /// </summary>
    public GameObject[] Pages;

    /// <summary>
    /// Номер активной вкладки.
    /// </summary>
    private int _activeTabNo = -1;


    /// <summary>
    /// Делает вкладку активной.
    /// </summary>
    /// <param name="tabNo"></param>
    public void SetActiveTab(int tabNo)
    {
        if (_activeTabNo == tabNo)
        {
            return;
        }

        _activeTabNo = tabNo;
        for (int i = 0; i < Pages.Length; i++)
        {
            Pages[i].SetActive(false);
        }
        Pages[tabNo].SetActive(true);

        InventoryController.Instance.ReturnCursorItemToInventory();
    }

    public int getActivateTab()
    {
        return _activeTabNo;
    }
}
