using System.Collections.Generic;

using UnityEngine;

/// <summary>
/// Data-описание условия отсутствия текущей цели.
/// </summary>
[CreateAssetMenu(
    fileName = "TargetLostCondition",
    menuName = "Creatures/Conditions/Target Lost")]
public class TargetLostConditionDefinition
    : CreatureConditionDefinition
{
    public override ICreatureStateCondition CreateCondition(
        CreatureStateContext context,
        IReadOnlyDictionary<CreatureStateDefinition, ICreatureState> states)
    {
        return new TargetLostCondition(context.TargetProvider);
    }
}