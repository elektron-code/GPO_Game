using UnityEngine;

/// <summary>
/// Конкретная реализация квеста на устранение противников.
/// Наследует базовый функционал и добавляет специфичную логику.
/// </summary>
public class KillQuest : QuestBase
{
    /// <summary>
    /// Возвращает и задает врага.
    /// </summary>
    public EnemySO Enemy { get; set; }

    /// <summary>
    /// Создает экземпляр класса <see cref="KillQuest"./>
    /// </summary>
    public KillQuest()
    {
        QuestName = "Устранение врагов";
    }

    /// <summary>
    /// Обновляет прогресс квеста при убийстве врага.
    /// </summary>
    /// <param name="enemyID"></param>
    private void EnemyKilled(string enemyID)
    {
        if (enemyID == Enemy.enemyID)
        {
            AddProgress(1);
            Debug.LogError("EnemyKilled вызвался");
        }
        Debug.LogError("Квест услышал смерть врага с ID: " + enemyID);
    }

    /// <summary>
    /// Проверяет выполнены ли условия завершения квеста.
    /// </summary>
    /// <returns></returns>
    public override bool CheckCompletion()
    {
        if (CurrentAmount >= RequiredAmount)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// Подписывает на события.
    /// </summary>
    public override void Initialize()
    {
        QuestManager.OnEnemyKilled += EnemyKilled;
        Debug.LogError("OnEnemyKilled в Initialize работает");
    }

    /// <summary>
    /// Отписывает от событий.
    /// </summary>
    public override void Dispose()
    {
        QuestManager.OnEnemyKilled -= EnemyKilled;
    }

    /// <summary>
    /// Увеличивает прогресс квеста.
    /// </summary>
    /// <param name="amount">Количество, которое нужно добавить.</param>
    public override void AddProgress(int amount)
    {
        if (_isCompleted) return;

        CurrentAmount += amount;
    }

    /// <summary>
    /// Возвращает описание для прогресса квеста.
    /// </summary>
    /// <returns></returns>
    public override string GetProgressString()
    {
        QuestStepState questState = QuestStepState.Normal;

        if (CheckCompletion())
        {
            questState = QuestStepState.ReadyToHandIn;
        }

        _progress = $"Устрани {RequiredAmount} {Enemy.enemyName}\t {CurrentAmount}/{RequiredAmount}";

        return QuestUIHelper.WrapColor(_progress, questState);
    }

    /// <summary>
    /// Увеличивает прогресс шага квеста в зависимости
    /// от типа шага.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо добавить.</param>
    /// <param name="step">Шаг квеста, которому обновляем прогресс.</param>
    public override void AddProgress(int amount, AtomStep step)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Уменьшает прогресс квеста..
    /// </summary>
    /// <param name="amount">Количество, которое нужно уменьшить.</param>
    public override void RemoveProgress(int amount)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Уменьшает прогресс шага квеста.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо уменьшить.</param>
    /// <param name="step">Шаг квеста.</param>
    public override void RemoveProgress(int amount, AtomStep step)
    {
        throw new System.NotImplementedException();
    }
}
