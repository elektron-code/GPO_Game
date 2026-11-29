using UnityEngine;

/// <summary>
/// Определяет runtime-состояние побега.
/// </summary>
[CreateAssetMenu(
    fileName = "FleeState",
    menuName = "Creatures/States/Flee")]
public class FleeStateDefinition : CreatureStateDefinition
{
    /// <summary>
    /// Создаёт экземпляр состояния побега.
    /// </summary>
    public override ICreatureState CreateState(
        CreatureStateContext context)
    {
        return new FleeState(context);
    }
}
