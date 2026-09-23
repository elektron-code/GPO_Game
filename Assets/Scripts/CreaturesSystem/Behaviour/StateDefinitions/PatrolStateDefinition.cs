using UnityEngine;

/// <summary>
/// Data-описание состояния патрулирования.
/// Runtime-логика создаётся через PatrolState.
/// </summary>
[CreateAssetMenu(
    fileName = "PatrolStateDefinition",
    menuName = "Creatures/States/Patrol")]
public class PatrolStateDefinition : CreatureStateDefinition
{
    public override ICreatureState CreateState(CreatureStateContext context)
    {
        return new PatrolState(context);
    }
}