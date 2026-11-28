using UnityEngine;

/// <summary>
/// Оценивает целесообразность действия с учётом агрессивности существа.
/// </summary>
[CreateAssetMenu(
    fileName = "AggressionConsideration",
    menuName = "Creatures/Utility AI/Considerations/Aggression")]
public class AggressionConsideration : ConsiderationDefinition
{
    [SerializeField]
    private bool _inverse;

    /// <summary>
    /// Вычисляет оценку на основе уровня агрессивности существа.
    /// </summary>
    /// <param name="context">Контекст существа.</param>
    /// <param name="currentState">Текущее состояние существа.</param>
    /// <returns>Оценка фактора в диапазоне от 0 до 1.</returns>
    public override float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState)
    {
        float value = context.Personality.Aggression;

        return _inverse ? 1f - value : value;
    }
}