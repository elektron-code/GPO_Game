using System.Collections.Generic;

using UnityEngine;

/// <summary>
/// Описывает полный граф поведения конкретного типа существа.
/// Содержит набор состояний и переходов между ними.
/// Не содержит runtime-состояние.
/// </summary>
[CreateAssetMenu(
    fileName = "BehaviorDefinition",
    menuName = "Creatures/Behavior Definition")]
public class CreatureBehaviorDefinition : ScriptableObject
{
    [SerializeField]
    private CreatureStateDefinition _initialState;

    [SerializeField]
    private List<CreatureStateDefinition> _states = new();

    [SerializeField]
    private List<CreatureTransitionDefinition> _transitions = new();

    public CreatureStateDefinition InitialState => _initialState;

    [SerializeField]
    private RelationshipProfile _relationshipProfile;

    public IReadOnlyList<CreatureStateDefinition> States => _states;

    public IReadOnlyList<CreatureTransitionDefinition> Transitions => _transitions;

    public RelationshipProfile RelationshipProfile => _relationshipProfile;

}