using UnityEngine;
using VContainer;

public class TabsController : MonoBehaviour
{
    [Inject] private ItemDropHandler _dropHandler;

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
    public void SetActiveTab(int tabNo, bool isActive = true)
    {
        if (!isActive)
        {
            Pages[tabNo].SetActive(false);
            _activeTabNo = -1;
            return;
        }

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

        _dropHandler.ReturnCursorItemToInventory();
    }

    public int getActiveTab()
    {
        return _activeTabNo;
    }
}
