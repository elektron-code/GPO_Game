using UnityEngine;

/// <summary>
/// Data-описание состояния ожидания.
/// Само runtime-поведение реализуется через IdleState.
/// </summary>
[CreateAssetMenu(
    fileName = "IdleStateDefinition",
    menuName = "Creatures/States/Idle")]
public class IdleStateDefinition : CreatureStateDefinition
{
    public override ICreatureState CreateState(CreatureStateContext context)
    {
        return new IdleState(context);
    }
}
