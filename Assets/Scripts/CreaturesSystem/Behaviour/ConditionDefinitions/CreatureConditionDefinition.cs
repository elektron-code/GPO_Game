using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Data-описание условия перехода между состояниями.
/// При построении поведения создаёт runtime-условие.
/// </summary>
public abstract class CreatureConditionDefinition : ScriptableObject
{
    public abstract ICreatureStateCondition CreateCondition(
        CreatureStateContext context,
        IReadOnlyDictionary<CreatureStateDefinition, ICreatureState> states);
}