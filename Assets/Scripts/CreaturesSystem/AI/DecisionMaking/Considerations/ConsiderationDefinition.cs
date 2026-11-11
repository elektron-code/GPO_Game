using UnityEngine;

/// <summary>
/// Описывает отдельный фактор, влияющий на целесообразность выполнения действия для системы принятия решений.
/// </summary>
public abstract class ConsiderationDefinition : ScriptableObject
{
    /// <summary>
    /// Вычисляет оценку фактора для текущей ситуации существа.
    /// </summary>
    /// <param name="context">Контекст с данными и зависимостями существа.</param>
    /// <param name="currentState">Состояние, которое выполняется в данный момент.</param>
    /// <returns>Оценка фактора в диапазоне от 0 до 1.</returns>
    public abstract float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState);
}