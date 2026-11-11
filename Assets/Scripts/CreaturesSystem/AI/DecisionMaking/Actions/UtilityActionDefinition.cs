using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Описывает действие Utility AI: состояние, которое оно запускает,
/// и набор факторов, определяющих целесообразность его выполнения.
/// </summary>
[CreateAssetMenu(
    fileName = "UtilityAction",
    menuName = "Creatures/Utility AI/Action")]
public class UtilityActionDefinition : ScriptableObject
{
    [SerializeField]
    private CreatureStateDefinition _state;

    [SerializeField]
    private List<ConsiderationDefinition> _considerations = new();

    /// <summary>
    /// Определение состояния, которое будет запущено при выборе действия.
    /// </summary>
    public CreatureStateDefinition State => _state;

    /// <summary>
    /// Факторы, используемые для вычисления оценки действия.
    /// </summary>
    public IReadOnlyList<ConsiderationDefinition> Considerations => _considerations;

    /// <summary>
    /// Вычисляет итоговую оценку действия для текущей ситуации существа.
    /// </summary>
    /// <param name="context">Контекст существа.</param>
    /// <param name="currentState">Текущее состояние существа.</param>
    /// <returns>Итоговая оценка действия.</returns>
    public float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState)
    {
        return UtilityCalculator.Calculate(
            _considerations,
            context,
            currentState);
    }
}