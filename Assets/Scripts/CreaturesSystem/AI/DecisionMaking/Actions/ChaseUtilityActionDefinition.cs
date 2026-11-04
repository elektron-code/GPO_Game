using UnityEngine;

/// <summary>
/// Простая реализация оценки для тестов. Позже будет переработано.
/// </summary>
[CreateAssetMenu(
    fileName = "ChaseUtilityAction",
    menuName = "Creatures/Utility Actions/Chase")]
public class ChaseUtilityActionDefinition : UtilityActionDefinition
{
    public override float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState)
    {
        return context.TargetProvider != null &&
               context.TargetProvider.HasTarget
            ? 100f
            : 0f;
    }
}
