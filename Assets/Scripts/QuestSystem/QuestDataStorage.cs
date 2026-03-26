using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Хранит шаблоны описаний квестов и методы для работы с шаблонами квестовой
/// системы. 
/// </summary>
public static class QuestDataStorage
{
    private static Dictionary<AtomType, string[]> targetDatabase;
    private static List<string> collectQuestTemplates;
    private static List<string> killQuestTemplates;
    private static List<string> reachQuestTemplates;

    /// <summary>
    /// Создает экземпляр класса <see cref="QuestDataStorage">.
    /// </summary>
    static QuestDataStorage()
    {
        InitializeTargetDatabase();
        InitializeTemplates();
    }

    /// <summary>
    /// Инициализирует словарь целей.
    /// </summary>
    private static void InitializeTargetDatabase()
    {
        targetDatabase = new Dictionary<AtomType, string[]>
        {
            { AtomType.COLLECT, new string[] { "0001", "0002", "0003", "0004", "0005" } },
            { AtomType.ELIMINATE, new string[] { "0001", "0002"} },
        };
    }

    /// <summary>
    /// Инициализирует шаблоны описаний квестов.
    /// </summary>
    private static void InitializeTemplates()
    {
        collectQuestTemplates = new List<string>()
        {
            "Мне нужно [количество] [объект]. Не мог бы ты помочь?",
            "Я ищу [количество] [объект]. Мне нужно для дома.",
            "Мне срочно нужно [количество] [объект]. Доставить как можно быстрее!"
        };

        killQuestTemplates = new List<string>()
        {
            "Монстры [тип] атакуют нашу деревню! Убей [количество] из них.",
            "Нам нужно очистить территорию от [тип]. Уничтожь [количество].",
            "Охотник ищет помощь против [тип]. Принеси доказательства убийства [количество]."
        };

        reachQuestTemplates = new List<string>()
        {
            "Разведчики сообщают о странных явлениях. " +
            "Сходи и проверь, что там происходит.",
            "Доберись до этого места. Посмотри, что там происходит."
        };
    }

    /// <summary>
    /// Генерирует описание для квеста на сбор из шаблонов
    /// </summary>
    public static string GetCollectDescription(Item item, int amount)
    {
        // Выбор случайного шаблона
        string template = collectQuestTemplates[UnityEngine.Random.Range(0, collectQuestTemplates.Count)];
        // Замена плейсхолдеров на реальные значения
        return template.Replace("[количество]", amount.ToString())
                      .Replace("[объект]", item.Name);
    }

    /// <summary>
    /// Генерирует описание для квеста на убийство из шаблонов
    /// </summary>
    public static string GetKillDescription(EnemySO enemy, int amount)
    {
        string template = killQuestTemplates[UnityEngine.Random.Range(0,
        killQuestTemplates.Count)];

        string enemyName = enemy.enemyName;

        return template.Replace("[количество]", amount.ToString())
                      .Replace("[тип]", enemyName);
    }

    /// <summary>
    /// Возвращает описание для квеста по достижению цели.
    /// </summary>
    /// <returns></returns>
    public static string GetReachDescription()
    {
        return reachQuestTemplates[UnityEngine.Random.Range(0, 
            reachQuestTemplates.Count)];
    }
}
