using UnityEngine;

/// <summary>
/// Базовый класс для всех квестов
/// </summary>
public abstract class QuestBase : ScriptableObject
{
    /// <summary>
    /// Строка прогресса квеста.
    /// </summary>
    private protected string _progress;

    /// <summary>
    /// Возвращает и задает уникальный идентификатор квеста.
    /// </summary>
    public string QuestID { get; set; }

    /// <summary>
    /// Возвращает и задет название квеста для отображения.
    /// </summary>
    public string QuestName { get; set; }

    /// <summary>
    /// Возвращает и задет описание задачи для игрока.
    /// </summary>
    public string QuestDescription { get; set; }

    /// <summary>
    /// Возвращает и задет текущее количество.
    /// </summary>
    public int CurrentAmount { get; set; }

    /// <summary>
    /// Возвращает требуемое количество.
    /// </summary>
    public int RequiredAmount { get; set; }

    /// <summary>
    /// Количество награды, выдаваемое после
    /// завершения квеста.
    /// </summary>
    public Reward RewardAmount;

    /// <summary>
    /// Возвращает и задет тип квеста.
    /// </summary>
    public QuestType QuestType { get; set; }

    /// <summary>
    /// Возвращает и задет статус квеста.
    /// </summary>
    public QuestStatus Status { get; set; }

    /// <summary>
    /// Флаг, показывающий выполнен ли квест.
    /// </summary>
    public bool IsCompleted => CurrentAmount >= RequiredAmount;

    /// <summary>
    /// Увеличивает прогресс квеста.
    /// </summary>
    /// <param name="amount">Количество, которое нужно добавить.</param>
    public abstract void AddProgress(int amount);

    /// <summary>
    /// Увеличивает прогресс шага квеста в зависимости
    /// от типа шага.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо добавить.</param>
    /// <param name="step">Шаг квеста, которому обновляем прогресс.</param>
    public abstract void AddProgress(int amount, AtomStep step);

    /// <summary>
    /// Уменьшает прогресс квеста..
    /// </summary>
    /// <param name="amount">Количество, которое нужно уменьшить.</param>
    public abstract void RemoveProgress(int amount);

    /// <summary>
    /// Уменьшает прогресс шага квеста.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо уменьшить.</param>
    /// <param name="step">Шаг квеста.</param>
    public abstract void RemoveProgress(int amount, AtomStep step);

   /// <summary>
   /// Подписывает на события.
   /// </summary>
    public abstract void Initialize();

    /// <summary>
    /// Отписывает от событий.
    /// </summary>
    public abstract void Dispose();

    /// <summary>
    /// Возвращает описание для прогресса квеста.
    /// </summary>
    /// <returns></returns>
    public abstract string GetProgressString();

    /// <summary>
    /// Проверяет выполнены ли условия завершения квеста.
    /// </summary>
    /// <returns>True если квест можно завершить, иначе False</returns>
    public abstract bool CheckCompletion();
}
