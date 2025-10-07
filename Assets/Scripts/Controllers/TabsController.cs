using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Управляет переключением вкладок.
/// </summary>
public class TabsController : MonoBehaviour
{
    public Image[] TabImages;
    public GameObject[] Pages;

    private int _activeTabNo = -1;

    void Start()
    {
        ActivateTab(0);
        _activeTabNo = 0;
    }

    /// <summary>
    /// Делает вкладку активной.
    /// </summary>
    /// <param name="tabNo"></param>
    public void ActivateTab(int tabNo)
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
}
