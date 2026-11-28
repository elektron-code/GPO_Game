using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Преобразует ScriptableObject definitions в runtime объекты.
/// </summary>
public class CreatureBehaviorBuilder
{
    /// <summary>
    /// Преобразует ScriptableObject definitions в runtime объекты.
    /// </summary>
    public CreatureBrain Build(
        CreatureBehaviorDefinition definition,
        CreatureStateContext context,
        RelationshipResolver relationshipResolver)
    {
        ValidateDefinition(definition);

        Dictionary<CreatureStateDefinition, ICreatureState> states =
            CreateStates(definition, context);

        ValidateActions(definition, states);

        CreatureStateMachine stateMachine = new CreatureStateMachine();

        ICreatureState initialState = states[definition.InitialState];
        stateMachine.ChangeState(initialState);

        CreatureDecisionMaker decisionMaker =
            new CreatureDecisionMaker(
                context,
                definition.UtilityActions,
                states);

        PerceivedEnemyTargetSelector targetSelector =
            new PerceivedEnemyTargetSelector(
                context.Perception,
                relationshipResolver,
                context.TargetProvider);

        return new CreatureBrain(
            stateMachine,
            decisionMaker,
            context.Perception,
            targetSelector);
    }

    private Dictionary<CreatureStateDefinition, ICreatureState>
        CreateStates(
            CreatureBehaviorDefinition definition,
            CreatureStateContext context)
    {
        Dictionary<CreatureStateDefinition, ICreatureState> states = new();

        foreach (CreatureStateDefinition stateDefinition in definition.States)
        {
            if (stateDefinition == null)
                continue;

            if (states.ContainsKey(stateDefinition))
                throw new InvalidOperationException(
                    $"State {stateDefinition.name} is listed more than once.");

            states.Add(
                stateDefinition,
                stateDefinition.CreateState(context));
        }

        return states;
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

        if (definition.UtilityActions == null ||
            definition.UtilityActions.Count == 0)
        {
            throw new InvalidOperationException(
                $"Behavior {definition.name} has no Utility Actions.");
        }
    }

    private void ValidateActions(
        CreatureBehaviorDefinition definition,
        IReadOnlyDictionary<CreatureStateDefinition, ICreatureState> states)
    {
        foreach (UtilityActionDefinition action in definition.UtilityActions)
        {
            if (action == null)
                continue;

            if (action.State == null)
                throw new InvalidOperationException(
                    $"Utility Action {action.name} has no State assigned.");

            if (!states.ContainsKey(action.State))
                throw new InvalidOperationException(
                    $"State {action.State.name} referenced by Utility Action " +
                    $"{action.name} is not part of behavior {definition.name}.");
        }
    }
}
