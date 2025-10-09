using UnityEngine;

/// <summary>
/// Базовый класс для всех квестов
/// </summary>
public abstract class QuestBase : ScriptableObject
{
    // Уникальный идентификатор квеста
    public string QuestID { get; set; }

    // Название квеста для отображения
    public string QuestName { get; set; }

    // Описание задачи для игрока
    public string QuestDescription { get; set; }

    // Тип квеста (Collect, Kill, etc.)
    public QuestType QuestType { get; set; }

    // Текущее состояние квеста в жизненном цикле
    public QuestStatus Status { get; set; }

    /// <summary>
    /// Проверяет выполнены ли условия завершения квеста
    /// </summary>
    /// <returns>True если квест можно завершить, иначе False</returns>
    public abstract bool CheckCompletion();

}
