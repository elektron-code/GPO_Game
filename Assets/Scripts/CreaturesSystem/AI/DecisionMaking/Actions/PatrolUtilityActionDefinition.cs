using UnityEngine;

/// <summary>
/// Простая реализация оценки для тестов. Позже будет переработано.
/// </summary>
[CreateAssetMenu(
    fileName = "PatrolUtilityAction",
    menuName = "Creatures/Utility Actions/Patrol")]
public class PatrolUtilityActionDefinition : UtilityActionDefinition
{
    public override float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState)
    {
        if (context.TargetProvider != null &&
            context.TargetProvider.HasTarget)
        {
            return 0f;
        }

        if (currentState is PatrolState patrol)
            return patrol.HasReachedTarget ? 0f : 30f;

        if (currentState is IdleState idle)
            return idle.HasFinished ? 30f : 0f;

        if (currentState is ChaseState)
            return 30f;

        return 0f;
    }
}
