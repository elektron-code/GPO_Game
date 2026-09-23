using UnityEngine;

/// <summary>
/// Data-описание состояния преследования.
/// </summary>
[CreateAssetMenu(
    fileName = "ChaseStateDefinition",
    menuName = "Creatures/States/Chase")]
public class ChaseStateDefinition : CreatureStateDefinition
{
    public override ICreatureState CreateState(CreatureStateContext context)
    {
        return new ChaseState(context, context.TargetProvider);
    }
}