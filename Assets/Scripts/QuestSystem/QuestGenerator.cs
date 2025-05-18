using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Генератор квестов.
/// </summary>
public class QuestGenerator : MonoBehaviour
{
    /// <summary>
    /// Счетчик.
    /// </summary>
    private int _counter;

    /// <summary>
    /// Случайное значение.
    /// </summary>
    private int _randomValue;

    /// <summary>
    /// id предмета.
    /// </summary>
    private string _id;

    /// <summary>
    /// Квест.
    /// </summary>
    private Quest _quest;

    /// <summary>
    /// Возвращает и задает квест.
    /// </summary>
    public Quest Quest
    {
        get { return _quest; }
        set { _quest = value; }
    }

    /// <summary>
    /// Шаблоны описания для квеста.
    /// </summary>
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

    /// <summary>
    /// Создает объект квеста.
    /// </summary>
    /// <returns>Объект квеста.</returns>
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

    /// <summary>
    /// Выбирает случайно предмет для квеста.
    /// </summary>
    /// <returns>Объект item.</returns>
    private Item GetRandomItem()
    {
        _randomValue = UnityEngine.Random.Range(1, 5);

        _id = "000" + Convert.ToString(_randomValue);

        Item item = ItemController.Instance.GetItem(_id);

        return item;
    }

    /// <summary>
    /// Выбирает случайное количество предметов, которые надо принести для
    /// квеста.
    /// </summary>
    /// <returns></returns>
    private int GetRandomAmount()
    {
        int randomAmount = UnityEngine.Random.Range(2, 6);
        return randomAmount;
    }

    /// <summary>
    /// Выбирает описание для квеста.
    /// </summary>
    /// <param name="questType">Тип квеста.</param>
    /// <param name="item">Предмет квеста.</param>
    /// <param name="amount">Количество предметов для квеста.</param>
    /// <returns></returns>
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

    /*
    public void SpawnQuest()
    {
        Debug.Log("SpawnQuest() called");
        Quest = GenerateQuest();

        Debug.Log(Quest.questDescription + "\n" + Quest.questType + "\n" +
            Quest.questAmount +"\n");
    } */
}

