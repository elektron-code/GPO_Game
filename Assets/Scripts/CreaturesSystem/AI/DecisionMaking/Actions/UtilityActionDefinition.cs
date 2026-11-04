using UnityEngine;

/// <summary>
/// Описывает вариант поведения, который может выбрать Utility AI.
/// Связывает оценку поведения с определением выполняемого состояния.
/// </summary>
public abstract class UtilityActionDefinition : ScriptableObject
{
    [SerializeField]
    private CreatureStateDefinition _state;

    public CreatureStateDefinition State => _state;

    /// <summary>
    /// Возвращает оценку целесообразности действия.
    /// Чем выше оценка, тем предпочтительнее действие.
    /// Ноль означает, что действие сейчас не подходит.
    /// </summary>
    public abstract float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState);
}
