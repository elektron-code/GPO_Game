using Newtonsoft.Json;
using System.Drawing;
using UnityEngine;

/// <summary>
/// Конкретная реализация квеста на достижение точки.
/// Наследует базовый функционал и добавляет специфичную логику.
/// </summary>
public class ReachQuest : QuestBase
{
    /// <summary>
    /// Флаг, определяющий достигнута ли точка.
    /// </summary>
    //private bool _isReached = false;

    [JsonIgnore]
    /// <summary>
    /// Точка, которой нужно достичь.
    /// </summary>
    public ReachPoint Target{ get; set; }

    /// <summary>
    /// Координаты точки.
    /// </summary>
    public Vector2 TargetPosition { get; set; }

    [JsonProperty]
    public bool IsReached { get; private set; }

    /// <summary>
    /// Создает экземпляр класса <see cref="ReachQuest".>
    /// </summary>
    public ReachQuest()
    {
        QuestName = "Путешествие";
        IsReached = false;
    }

    /// <summary>
    /// Переводит флаг в состояние true.
    /// </summary>
    /*public void IsReached()
    {
        _isReached = true;
    }*/

    /// <summary>
    /// Обрабатывает достижение точки.
    /// </summary>
    private void PointReached(ReachPoint reachedPoint)
    {
        // Проверяем, совпадает ли достигнутая точка с целевой точкой этого квеста
        if (Target != null && reachedPoint == Target)
        {
            CurrentAmount++;
            //IsReached();
            IsReached = true;
        }
    }

    /// <summary>
    /// Проверяет выполнение условий завершения квеста.
    /// </summary>
    /// <returns></returns>
    public override bool CheckCompletion()
    {
        return IsReached;
    }

    /// <summary>
    /// Подписывает на события.
    /// </summary>
    public override void Initialize()
    {
        QuestManager.OnReached += PointReached;
        Debug.LogError("OnReached в Initialize работает");

    }

    /// <summary>
    /// Отписывает от событий.
    /// </summary>
    public override void Dispose()
    {
        QuestManager.OnReached -= PointReached;
        Debug.LogError("OnReached в Initialize работает");
    }

    /// <summary>
    /// Возвращает описание для прогресса шага квеста.
    /// </summary>
    /// <returns></returns>
    public override string GetProgressString()
    {
        QuestStepState questState = QuestStepState.Normal;

        if (CheckCompletion())
        {
            questState = QuestStepState.ReadyToHandIn;
        }

        _progress = $"Достигни точки        {CurrentAmount}/1";

        return QuestUIHelper.WrapColor(_progress, questState);
    }

    /// <summary>
    /// Увеличивает прогресс квеста.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо добавить.</param>
    public override void AddProgress(int amount)
    {
        Debug.Log("Метод не реализован");
    }

    /// <summary>
    /// Увеличивает прогресс шага квеста.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо добавить.</param>
    /// <param name="step">Шаг квеста, которому обновляем прогресс.</param>
    /// <exception cref="System.NotImplementedException"></exception>
    public override void AddProgress(int amount, AtomStep step)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Уменьшает прогресс квеста.
    /// </summary>
    /// <param name="amount">Количество, которое нужно уменьшить.</param>
    public override void RemoveProgress(int amount)
        { throw new System.NotImplementedException(); }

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
