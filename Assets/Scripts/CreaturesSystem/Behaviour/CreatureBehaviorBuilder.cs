using System;
using System.Collections.Generic;

/// <summary>
/// Преобразует ScriptableObject definitions в runtime-объекты.
/// </summary>
public class CreatureBehaviorBuilder
{
    /// <summary>
    /// Создаёт систему поведения существа на основе конфигурации.
    /// </summary>
    /// <param name="definition">Конфигурация поведения.</param>
    /// <param name="context">Контекст существа.</param>
    /// <param name="relationshipResolver">Система определения отношений.</param>
    /// <returns>Созданный мозг существа.</returns>
    public CreatureBrain Build(
        CreatureBehaviorDefinition definition,
        CreatureStateContext context,
        RelationshipResolver relationshipResolver)
    {
        ValidateDefinition(definition);

        Dictionary<CreatureStateDefinition, ICreatureState> states =
            CreateStates(definition, context);

        CreatureStateMachine stateMachine = new CreatureStateMachine();

        ICreatureState initialState =
            states[definition.InitialAction.State];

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

    /// <summary>
    /// Создаёт runtime-состояния на основе доступных Utility Actions.
    ///
    /// Если несколько действий ссылаются на одно определение состояния,
    /// соответствующий runtime-экземпляр создаётся только один раз.
    /// </summary>
    private Dictionary<CreatureStateDefinition, ICreatureState>
        CreateStates(
            CreatureBehaviorDefinition definition,
            CreatureStateContext context)
    {
        Dictionary<CreatureStateDefinition, ICreatureState> states = new();

        foreach (UtilityActionDefinition action in definition.UtilityActions)
        {
            CreatureStateDefinition stateDefinition = action.State;

            if (states.ContainsKey(stateDefinition))
                continue;

            states.Add(
                stateDefinition,
                stateDefinition.CreateState(context));
        }

        return states;
    }

    /// <summary>
    /// Проверяет корректность конфигурации поведения.
    /// </summary>
    private void ValidateDefinition(CreatureBehaviorDefinition definition)
    {
        if (definition == null)
            throw new ArgumentNullException(nameof(definition));

        if (definition.InitialAction == null)
            throw new InvalidOperationException(
                $"Behavior {definition.name} has no Initial Action.");

        if (definition.UtilityActions == null ||
            definition.UtilityActions.Count == 0)
        {
            throw new InvalidOperationException(
                $"Behavior {definition.name} has no Utility Actions.");
        }

        bool initialActionFound = false;

        foreach (UtilityActionDefinition action in definition.UtilityActions)
        {
            if (action == null)
                throw new InvalidOperationException(
                    $"Behavior {definition.name} contains a null Utility Action.");

            if (ReferenceEquals(action, definition.InitialAction))
                initialActionFound = true;

            if (action.State == null)
                throw new InvalidOperationException(
                    $"Utility Action {action.name} has no State assigned.");
        }

        if (!initialActionFound)
        {
            throw new InvalidOperationException(
                $"Initial Action {definition.InitialAction.name} " +
                $"is not part of behavior {definition.name}.");
        }
    }
}
