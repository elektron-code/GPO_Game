using System.Collections.Generic;
using System;
using System.Linq;

/// <summary>
/// Строит runtime-граф поведения из data-описания.
/// Преобразует ScriptableObject definitions в runtime states,
/// conditions, transitions и nodes.
/// </summary>
public class CreatureBehaviorBuilder
{
    public CreatureBrain Build(CreatureBehaviorDefinition definition, CreatureStateContext context)
    {
        ValidateDefinition(definition);

        Dictionary<CreatureStateDefinition, ICreatureState> states = 
            CreateStates(definition, context);

        Dictionary<ICreatureState, CreatureStateNode> nodes = 
            CreateNodes(definition, context, states);

        ICreatureState initialState = states[definition.InitialState];

        CreatureStateMachine stateMachine = new CreatureStateMachine();

        stateMachine.ChangeState(initialState);

        RelationshipResolver relationshipResolver = 
            new RelationshipResolver(definition.RelationshipProfile);

        PerceivedEnemyTargetSelector targetSelector =
            new PerceivedEnemyTargetSelector(
                context.Perception,
                relationshipResolver,
                context.TargetProvider);

        return new CreatureBrain(
            stateMachine,
            nodes,
            context.Perception,
            targetSelector);
    }

    private Dictionary<CreatureStateDefinition, ICreatureState> CreateStates
        (CreatureBehaviorDefinition definition, CreatureStateContext context)
    {
        Dictionary<CreatureStateDefinition, ICreatureState> states = new();

        foreach (CreatureStateDefinition stateDefinition in definition.States)
        {
            if (stateDefinition == null)
                continue;

            ICreatureState state = stateDefinition.CreateState(context);

            states.Add(stateDefinition, state);
        }

        return states;
    }

    private Dictionary<ICreatureState, CreatureStateNode> CreateNodes(
            CreatureBehaviorDefinition definition,
            CreatureStateContext context,
            IReadOnlyDictionary<CreatureStateDefinition, ICreatureState> states)
    {
        Dictionary<ICreatureState, List<CreatureStateTransition>> transitions =
            CreateTransitions(definition, context, states);

        Dictionary<ICreatureState, CreatureStateNode> nodes = new();

        foreach (KeyValuePair<CreatureStateDefinition, ICreatureState> pair in states)
        {
            transitions.TryGetValue( pair.Value, out List<CreatureStateTransition> stateTransitions);

            stateTransitions ??= new List<CreatureStateTransition>();

            nodes.Add(pair.Value, new CreatureStateNode(pair.Value, stateTransitions));
        }

        return nodes;
    }

    private Dictionary< ICreatureState, List<CreatureStateTransition>> CreateTransitions(
            CreatureBehaviorDefinition definition, 
            CreatureStateContext context,
            IReadOnlyDictionary<CreatureStateDefinition, ICreatureState> states)
    {
        Dictionary<ICreatureState, List<CreatureStateTransition>> result = new();

        foreach (CreatureTransitionDefinition transitionDefinition in definition.Transitions)
        {
            if (transitionDefinition == null)
                continue;

            if (!states.TryGetValue(transitionDefinition.SourceState, out ICreatureState sourceState))
            {
                throw new InvalidOperationException(
                    $"Source state " +
                    $"{transitionDefinition.SourceState.name} " +
                    $"is not part of the behavior.");
            }

            if (!states.TryGetValue(transitionDefinition.TargetState, out ICreatureState targetState))
            {
                throw new InvalidOperationException(
                    $"Target state " +
                    $"{transitionDefinition.TargetState.name} " +
                    $"is not part of the behavior.");
            }

            ICreatureStateCondition condition = transitionDefinition.Condition.CreateCondition(context, states);

            CreatureStateTransition transition = new CreatureStateTransition(condition, targetState);

            if (!result.TryGetValue(sourceState, out List<CreatureStateTransition> stateTransitions))
            {
                stateTransitions = new List<CreatureStateTransition>();

                result.Add(sourceState,  stateTransitions);
            }

            stateTransitions.Add(transition);
        }

        return result;
    }

    private void ValidateDefinition(CreatureBehaviorDefinition definition)
    {
        if (definition == null)
            throw new ArgumentNullException(nameof(definition));

        if (definition.InitialState == null)
            throw new InvalidOperationException(
                $"Behavior {definition.name} has no initial state.");

        if (!definition.States.Contains(definition.InitialState))
            throw new InvalidOperationException(
                $"Initial state {definition.InitialState.name} " +
                $"is not part of behavior {definition.name}.");
    }
}