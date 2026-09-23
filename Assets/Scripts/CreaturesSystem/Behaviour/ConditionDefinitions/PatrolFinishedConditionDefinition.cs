using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Data-описание условия завершения патрулирования.
/// </summary>
[CreateAssetMenu(
    fileName = "PatrolFinishedCondition",
    menuName = "Creatures/Conditions/Patrol Finished")]
public class PatrolFinishedConditionDefinition : CreatureConditionDefinition
{
    [SerializeField]
    private PatrolStateDefinition _patrolState;

    public override ICreatureStateCondition CreateCondition(
        CreatureStateContext context,
        IReadOnlyDictionary<CreatureStateDefinition, ICreatureState> states)
    {
        if (!states.TryGetValue(_patrolState, out ICreatureState state))
        {
            throw new KeyNotFoundException(
                $"State {_patrolState.name} is not part of the current behavior.");
        }

        PatrolState patrolState = state as PatrolState;
        if (patrolState == null)
        {
            throw new System.InvalidOperationException(
                $"State {_patrolState.name} must create a PatrolState.");
        }

        return new PatrolFinishedCondition(patrolState);
    }
}