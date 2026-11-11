using UnityEngine;

/// <summary>
/// Оценивает наличие текущей цели у существа.
/// </summary>
[CreateAssetMenu(
    fileName = "TargetAvailabilityConsideration",
    menuName = "Creatures/Utility AI/Considerations/Target Availability")]
public class TargetAvailabilityConsideration : ConsiderationDefinition
{
    /// <summary>
    /// Возвращает максимальную оценку, если у существа есть цель.
    /// </summary>
    /// <param name="context">Контекст существа.</param>
    /// <param name="currentState">Текущее состояние существа.</param>
    /// <returns>1, если цель существует, иначе 0.</returns>
    public override float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState)
    {
        return context.TargetProvider != null &&
               context.TargetProvider.HasTarget
            ? 1f
            : 0f;
    }
}