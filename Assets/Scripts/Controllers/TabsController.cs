using UnityEngine;
using UnityEngine.UI;

public class TabsController : MonoBehaviour
{
    /// <summary>
    /// Массив с изображениями вкладок (верхняя часть, которая управляет переключением между вкладками).
    /// </summary>
    public Image[] TabImages;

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
    public void setActivateTab(int tabNo)
    {
        if (_activeTabNo == tabNo)
        {
            return;
        }

        _activeTabNo = tabNo;
        for (int i = 0; i < Pages.Length; i++)
        {
            Pages[i].SetActive(false);
            TabImages[i].color = Color.grey;
        }
        Pages[tabNo].SetActive(true);
        TabImages[tabNo].color = Color.white;

        InventoryController.Instance.ReturnCursorItemToInventory();
    }

    public int getActivateTab()
    {
        return _activeTabNo;
    }
}
