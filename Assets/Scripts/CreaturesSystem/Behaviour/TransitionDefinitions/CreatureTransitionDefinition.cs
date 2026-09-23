using UnityEngine;

/// <summary>
/// Data-описание перехода между состояниями.
/// Определяет исходное состояние, условие перехода и целевое состояние.
/// </summary>
[System.Serializable]
public class CreatureTransitionDefinition
{
    [SerializeField]
    private CreatureStateDefinition _sourceState;

    [SerializeField]
    private CreatureConditionDefinition _condition;

    [SerializeField]
    private CreatureStateDefinition _targetState;

    public CreatureStateDefinition SourceState => _sourceState;
    public CreatureConditionDefinition Condition => _condition;
    public CreatureStateDefinition TargetState => _targetState;
}