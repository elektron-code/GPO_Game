using UnityEngine;
using UnityEngine.UI;

public class TabsController : MonoBehaviour
{
    public Image[] TabImages;
    public GameObject[] Pages;

    void Start()
    {
        ActivateTab(0);
    }

    /// <summary>
    /// Делает вкладку активной.
    /// </summary>
    /// <param name="tabNo"></param>
    public void ActivateTab(int tabNo)
    {
        for(int i = 0; i < Pages.Length; i++)
        {
            Pages[i].SetActive(false);
            TabImages[i].color = Color.grey;
        }
        Pages[tabNo].SetActive(true);
        TabImages[tabNo].color = Color.white;
    }
}
