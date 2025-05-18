using UnityEngine;

/// <summary>
/// Хранит данные о квесте.
/// </summary>
[CreateAssetMenu(fileName = "NewQuest", menuName = "Quest Generation/Quest")]
public class Quest : ScriptableObject
{
    /// <summary>
    /// Описание квеста.
    /// </summary>
    public string questDescription;

    /// <summary>
    /// Тип квеста.
    /// </summary>
    public QuestType questType;

    /// <summary>
    /// Количество предметов, которое надо принести для
    /// завершения квеста.
    /// </summary>
    public int questAmount;

    /// <summary>
    /// Предмет, который нужно принести по квесту.
    /// </summary>
    public Item questObject;
}
