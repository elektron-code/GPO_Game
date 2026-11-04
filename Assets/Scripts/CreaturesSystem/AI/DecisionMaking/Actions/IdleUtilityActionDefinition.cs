using UnityEngine;

/// <summary>
/// Простая реализация оценки для тестов. Позже будет переработано.
/// </summary>
[CreateAssetMenu(
    fileName = "IdleUtilityAction",
    menuName = "Creatures/Utility Actions/Idle")]
public class IdleUtilityActionDefinition : UtilityActionDefinition
{
    public override float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState)
    {
        if (currentState is IdleState idle)
            return idle.HasFinished ? 0f : 40f;

        if (currentState is PatrolState patrol &&
            patrol.HasReachedTarget)
        {
            return 40f;
        }

        return 0f;
    }
}
