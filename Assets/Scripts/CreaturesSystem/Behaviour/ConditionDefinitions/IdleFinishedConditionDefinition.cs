using System.Collections.Generic;
using System;

using UnityEngine;

/// <summary>
/// Data-описание условия завершения состояния Idle.
/// </summary>
[CreateAssetMenu(
    fileName = "IdleFinishedCondition",
    menuName = "Creatures/Conditions/Idle Finished")]
public class IdleFinishedConditionDefinition : CreatureConditionDefinition
{
    [SerializeField]
    private IdleStateDefinition _idleState;

    public override ICreatureStateCondition CreateCondition(
        CreatureStateContext context,
        IReadOnlyDictionary<CreatureStateDefinition, ICreatureState> states)
    {
        if (!states.TryGetValue(_idleState, out ICreatureState state))
        {
            throw new KeyNotFoundException(
                $"State {_idleState.name} is not part of the current behavior.");
        }

        IdleState idleState = state as IdleState;

        if (idleState == null)
        {
            throw new InvalidOperationException(
                $"State {_idleState.name} must create an IdleState.");
        }

        return new IdleFinishedCondition(idleState);
    }
}