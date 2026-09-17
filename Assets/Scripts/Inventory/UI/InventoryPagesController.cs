using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class InventoryPagesController : MonoBehaviour
{
    [Inject] ItemDropHandler _dropHanlder; 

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

    public int ActiveTabNo {  get { return _activeTabNo; } }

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
            TabImages[i].color = Color.grey;
        }
        Pages[tabNo].SetActive(true);
        TabImages[tabNo].color = Color.white;

        _dropHanlder.ReturnCursorItemToInventory();
    }
}
