using UnityEngine;
using UnityEngine.UI;

public class TabsController : MonoBehaviour
{
    public Image[] TabImages;
    public GameObject[] Pages;


    /// <summary>
    /// Делает вкладку активной.
    /// </summary>
    /// <param name="tabNo"></param>
    public void setActivateTab(int tabNo)
    {
        for(int i = 0; i < Pages.Length; i++)
        {
            Pages[i].SetActive(false);
            TabImages[i].color = Color.grey;
        }
        Pages[tabNo].SetActive(true);
        TabImages[tabNo].color = Color.white;
    }

    public int getActivateTab()
    {
        for (int i = 0; i < Pages.Length; i++)
        {
            if (Pages[i].activeSelf) return i;
        }
        return 0;
    }
}
