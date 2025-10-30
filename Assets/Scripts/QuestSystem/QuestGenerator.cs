using System.Collections.Generic;
using System;
using UnityEngine;

/// <summary>
/// Создает квесты
/// </summary>
public class QuestGenerator : MonoBehaviour
{
    [Header("Description Templates")]
    public List<string> collectQuestTemplates = new List<string>()
    {
        "Мне нужно [количество] [объект]. Не мог бы ты помочь?",
        "Я ищу [количество] [объект]. Мне нужно для дома.",
        "Мне срочно нужно [количество] [объект]. Доставить как можно быстрее!"
    };

    public List<string> killQuestTemplates = new List<string>()
    {
        "Монстры [тип] атакуют нашу деревню! Убей [количество] из них.",
        "Нам нужно очистить территорию от [тип]. Уничтожь [количество].",
        "Охотник ищет помощь против [тип]. Принеси доказательства убийства [количество]."
    };

    /// <summary>
    /// Создает новый квест на сбор предметов со случайными параметрами
    /// </summary>
    public CollectQuest GenerateCollectQuest()
    {
        CollectQuest quest = ScriptableObject.CreateInstance<CollectQuest>();

        // Базовая настройка квеста
        quest.QuestType = QuestType.Collect;
        quest.QuestID = GenerateQuestID(); // Уникальный ID
        quest.TargetItem = GetRandomCollectibleItem(); // Случайный предмет
        //quest.TargetItem = ItemController.Instance.GetItem("0001");
        quest.RequiredAmount = UnityEngine.Random.Range(5, 16); // Случайное количество

        // Генерация описания из шаблонов
        quest.QuestDescription = GetCollectDescription(quest.TargetItem, quest.RequiredAmount);

        quest.Status = QuestStatus.NotAccepted;
        return quest;
    }

    /*
    /// <summary>
    /// Создает новый квест на убийство монстров со случайными параметрами
    /// </summary>
    public KillQuest GenerateKillQuest()
    {
        KillQuest quest = ScriptableObject.CreateInstance<KillQuest>();

        // Базовая настройка квеста
        quest.questType = QuestType.Kill;
        quest.questID = GenerateQuestID();
        quest.targetEnemyType = GetRandomEnemyType(); // Случайный тип монстра
        quest.requiredKills = UnityEngine.Random.Range(3, 11); // Случайное количество убийств

        // Баланс наград
        quest.experienceReward = quest.requiredKills * 15;
        quest.goldReward = quest.requiredKills * 8;

        // Генерация описания
        quest.questDescription = GetKillDescription(quest.targetEnemyType, quest.requiredKills);

        return quest;
    }
    */

    /// <summary>
    /// Генерирует уникальный ID для квеста на основе времени
    /// </summary>
    private string GenerateQuestID()
    {
        return $"QUEST_{DateTime.Now:yyyyMMddHHmmssfff}";
    }

    /// <summary>
    /// Выбирает случайный предмет из доступных для сбора
    /// </summary>
    private Item GetRandomCollectibleItem()
    {
        //return collectibleItems[UnityEngine.Random.Range(0, 5)];
        /// <summary>
        /// Выбирает случайно предмет для квеста.
        /// </summary>
        /// <returns>Объект item.</returns>

        int randomValue = UnityEngine.Random.Range(1, 5);

        string id = "000" + Convert.ToString(randomValue);

        Item item = ItemController.Instance.GetItem(id);

        return item;

    }

    /*
    /// <summary>
    /// Выбирает случайный тип монстра из доступных
    /// </summary>
    private EnemyType GetRandomEnemyType()
    {
        return enemyTypes[UnityEngine.Random.Range(0, enemyTypes.Length)];
    }
    */

    /// <summary>
    /// Генерирует описание для квеста на сбор из шаблонов
    /// </summary>
    private string GetCollectDescription(Item item, int amount)
    {
        // Выбор случайного шаблона
        string template = collectQuestTemplates[UnityEngine.Random.Range(0, collectQuestTemplates.Count)];
        // Замена плейсхолдеров на реальные значения
        return template.Replace("[количество]", amount.ToString())
                      .Replace("[объект]", item.Name);
    }

    /*
    /// <summary>
    /// Генерирует описание для квеста на убийство из шаблонов
    /// </summary>
    private string GetKillDescription(EnemyType enemyType, int amount)
    {
        string template = killQuestTemplates[UnityEngine.Random.Range(0, killQuestTemplates.Count)];
        return template.Replace("[количество]", amount.ToString())
                      .Replace("[тип]", enemyType.displayName);
    }
    */
}
