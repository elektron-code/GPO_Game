using System.Collections.Generic;
using UnityEngine;

public class PotionCraftController : MonoBehaviour
{
    [SerializeField] private string _baseIngredient { set; get; } = "";
    [SerializeField] private string _firstIngredient = ""; // поместить по слотам?
    [SerializeField] private string _secondIngredient = "";

    public List<GameObject> contextMenuItemList = new List<GameObject>();

    // Лист для тестов статусов (!!временно, потом сделать через код) 
    // Данный список предполагает инициализацию статусов, которые будут присвоены объектам Item[n]
    // Должны быть ингредиенты (вода, масло, трава, мох), но сделал напрямую передачу в получаемое зелье
    public List<string> contextMenuItemStatusList = new() { "Зелье", "Намазка", "Heal 25 hp", "Heal 50 hp", "Take 20 damage" }; 

    public CraftSlotController[] CraftSlot;
    public GameObject PotionSlot;
    public PotionStat PotionStat;

    public void Start()
    {
        // Добавляет дочерние объекты в список предметов в контекстном меню
        foreach (Transform child in transform)
        {
            if (child.gameObject.activeInHierarchy)
            {
                contextMenuItemList.Add(child.gameObject);
            }
        }

        // Добавляет к каждому объекту в контекстном меню соответствующий статус из списка выше (!!тоже временно)
        for (int i = 0; i < contextMenuItemList.Count; i++)
        {
            GameObject child = contextMenuItemList[i];
            ContextMenuItem contextMenuItem = child.GetComponent<ContextMenuItem>();

            if (i < contextMenuItemStatusList.Count)
            {
                string status = contextMenuItemStatusList[i];
                contextMenuItem.SetItemStatus(status);
            }
        }

        // Проверка всех предметов в листе в ноде Context
        string debugMessage_CMItemList = "contextMenuItemList object names:\n";
        foreach (var obj in contextMenuItemList)
        {
            debugMessage_CMItemList += obj.name + "\n";
        }
        Debug.Log(debugMessage_CMItemList);
    }

    public void AllIngredientsCheck()
    {
        if ((_baseIngredient != "") && (_firstIngredient != ""))
        {
            PotionSlot.SetActive(true);
        }
        else
        {
            PotionSlot.SetActive(false);
        }
        PotionStat.UpdateStatText();
    }

    public void SetBaseIngredient(string baseIngredient)
    {
        _baseIngredient = baseIngredient;
        PotionStat.SetPotionType(baseIngredient);
    }

    public string GetBaseIngredient()
    {
        return _baseIngredient;
    }

    public void SetFirstIngredient(string firstIngredient)
    {
        _firstIngredient = firstIngredient;
        PotionStat.SetStatus(firstIngredient);
    }

    public string GetFirstIngredient()
    {
        return _firstIngredient;
    }

    public void SetSecondIngredient(string secondIngredient)
    {
        _secondIngredient = secondIngredient;
        PotionStat.SetStatusAdditional(secondIngredient);
    }

    public string GetSecondIngredient()
    {
        return _secondIngredient;
    }
}
