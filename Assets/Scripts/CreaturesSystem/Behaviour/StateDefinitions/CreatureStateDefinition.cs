using UnityEngine;

/// <summary>
/// Data-описание состояния поведения.
/// Определяет, какое runtime-состояние должно быть создано.
/// </summary>
public abstract class CreatureStateDefinition : ScriptableObject
{
    public abstract ICreatureState CreateState(CreatureStateContext context);
}
