using UnityEngine;


public abstract class QuestBase : ScriptableObject
{
    [Header("Basic Quest Info")]
    public string questID;           // Уникальный идентификатор квеста
    public string questName;         // Название квеста для отображения
    public string questDescription;  // Описание задачи для игрока

    [Header("Quest Configuration")]
    public QuestType questType;      // Тип квеста (Collect, Kill, etc.)
    public QuestStatus status;       // Текущее состояние квеста в жизненном цикле

    [Header("Rewards")]
    public int experienceReward;     // Количество опыта за выполнение
    public int goldReward;           // Количество золота за выполнение
    public Item[] itemRewards;       // Предметные награды (может быть пустым)

    /// <summary>
    /// Проверяет выполнены ли условия завершения квеста
    /// </summary>
    /// <returns>True если квест можно завершить, иначе False</returns>
    public abstract bool CheckCompletion();

    /// <summary>
    /// Генерирует строку с описанием текущего прогресса выполнения
    /// </summary>
    /// <returns>Форматированная строка прогресса</returns>
    public abstract string GetProgressDescription();

}
