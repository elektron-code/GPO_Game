using System;
using System.Collections.Generic;

/// <summary>
/// Выбирает следующее состояние на основе оценок Utility Actions.
/// Не управляет жизненным циклом состояний.
/// </summary>
public class CreatureDecisionMaker
{
    private readonly CreatureStateContext _context;

    private readonly IReadOnlyList<UtilityActionDefinition> _actions;

    private readonly IReadOnlyDictionary<
        CreatureStateDefinition, ICreatureState> _states;

    public CreatureDecisionMaker(
        CreatureStateContext context,
        IReadOnlyList<UtilityActionDefinition> actions,
        IReadOnlyDictionary<CreatureStateDefinition, ICreatureState> states)
    {
        _context = context ??
            throw new ArgumentNullException(nameof(context));

        _actions = actions ??
            throw new ArgumentNullException(nameof(actions));

        _states = states ??
            throw new ArgumentNullException(nameof(states));
    }

    public ICreatureState ChooseNextState(
        ICreatureState currentState)
    {
        ICreatureState bestState = currentState;
        float bestScore = 0f;

        foreach (UtilityActionDefinition action in _actions)
        {
            if (action == null)
                continue;

            if (!_states.TryGetValue(
                    action.State,
                    out ICreatureState candidateState))
            {
                continue;
            }

            float score = action.Evaluate(
                _context,
                currentState);

            if (score > bestScore)
            {
                bestScore = score;
                bestState = candidateState;
            }
        }

        // Если подходящего действия нет, продолжаем текущее.
        return bestState;
    }
}
