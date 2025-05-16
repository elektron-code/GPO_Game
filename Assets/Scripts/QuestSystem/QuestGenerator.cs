using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class QuestGenerator : MonoBehaviour
{
    private int _counter;

    private int _randomValue;

    private string _id;

    private Quest _quest;

    public Quest Quest
    {
        get { return _quest; }
        set { _quest = value; }
    }

    //Пример спавна квеста на доске объявлений
   /// <summary>
   /// public GameObject questUIPrefab;
   /// </summary>
   // public Transform questBoard;

    // Шаблоны описаний квестов (только для типа Collect)
    public List<string> collectQuestTemplates = new List<string>()
    {
        "Мне нужно [количество] [объект]. Не мог бы ты помочь?",
        "Я ищу [количество] [объект]. Мне нужно для дома.",
        "Мне срочно нужно [количество] [объект]. Доставить как можно быстрее!"
    };

    
    private void Start()
    {
        _counter = ItemController.Instance.Counter;
    }

    public Quest GenerateQuest()
    {
        Quest newQuest = ScriptableObject.CreateInstance<Quest>();

        newQuest.questType = QuestType.Collect;

        newQuest.questObject = GetRandomItem();

        while (newQuest.questObject.Type != ItemType.Resource)
        {
            newQuest.questObject = GetRandomItem();
        }

        newQuest.questAmount = GetRandomAmount();

        newQuest.questDescription = GetDescription(newQuest.questType, newQuest.questObject, newQuest.questAmount);

        return newQuest;
    }

    private Item GetRandomItem()
    {
        _randomValue = UnityEngine.Random.Range(1, 5);

        _id = "000" + Convert.ToString(_randomValue);

        Item item = ItemController.Instance.GetItem(_id);

        return item;
    }

    private int GetRandomAmount()
    {
        int randomAmount = UnityEngine.Random.Range(2, 6);
        return randomAmount;
    }

    private string GetDescription(QuestType questType, Item item, int amount)
    {
        string description = "";

        if (questType == QuestType.Collect)
        {
            string template = collectQuestTemplates[UnityEngine.Random.
            Range(0, collectQuestTemplates.Count)];

            description = template.Replace("[количество]", amount.
                ToString()).Replace("[объект]", item.Name);
        }

        return description;
    }

    public void SpawnQuest()
    {
        Debug.Log("SpawnQuest() called");
        Quest = GenerateQuest();
        //GameObject questUI = Instantiate(questUIPrefab, questBoard);
        //QuestUI questUIComponent = questUI.GetComponent<QuestUI>();

        Debug.Log(Quest.questDescription + "\n" + Quest.questType + "\n" +
            Quest.questAmount +"\n");
    }
}

