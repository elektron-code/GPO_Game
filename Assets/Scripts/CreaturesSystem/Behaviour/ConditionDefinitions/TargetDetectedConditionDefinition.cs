using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Data-описание условия обнаружения доступной цели.
/// </summary>
[CreateAssetMenu(
    fileName = "TargetDetectedCondition",
    menuName = "Creatures/Conditions/Target Detected")]
public class TargetDetectedConditionDefinition : CreatureConditionDefinition
{
    public override ICreatureStateCondition CreateCondition(
        CreatureStateContext context,
        IReadOnlyDictionary<CreatureStateDefinition, ICreatureState> states)
    {
        return new TargetDetectedCondition(context.TargetProvider);
    }
}