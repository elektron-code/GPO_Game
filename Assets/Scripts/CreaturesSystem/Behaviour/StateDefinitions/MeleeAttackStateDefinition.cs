using UnityEngine;

/// <summary>
/// Описание состояния атаки ближнего боя.
/// Создаёт runtime-экземпляр MeleeAttackState.
/// </summary>
[CreateAssetMenu(
    fileName = "MeleeAttackState",
    menuName = "Creatures/States/Melee Attack")]
public class MeleeAttackStateDefinition : CreatureStateDefinition
{
    public override ICreatureState CreateState(
        CreatureStateContext context)
    {
        return new MeleeAttackState(context);
    }
}
