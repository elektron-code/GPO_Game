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
    private readonly IReadOnlyDictionary<CreatureStateDefinition, ICreatureState> _states;

    /// <summary>
    /// Создаёт механизм выбора действий для существа.
    /// </summary>
    /// <param name="context">Контекст существа.</param>
    /// <param name="actions">Доступные действия Utility AI.</param>
    /// <param name="states">Созданные runtime-состояния.</param>
    public CreatureDecisionMaker(
        CreatureStateContext context,
        IReadOnlyList<UtilityActionDefinition> actions,
        IReadOnlyDictionary<CreatureStateDefinition, ICreatureState> states)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _actions = actions ?? throw new ArgumentNullException(nameof(actions));
        _states = states ?? throw new ArgumentNullException(nameof(states));
    }

    /// <summary>
    /// Выбирает состояние с наибольшей положительной оценкой.
    /// Если ни одно действие не получило оценку выше нуля,
    /// продолжает выполнение текущего состояния.
    /// </summary>
    /// <param name="currentState">Состояние, выполняемое в данный момент.</param>
    /// <returns>Выбранное состояние или текущее состояние, если переключение не требуется.</returns>
    public ICreatureState ChooseNextState(ICreatureState currentState)
    {
        ICreatureState bestState = currentState;
        float bestScore = 0f;

        foreach (UtilityActionDefinition action in _actions)
        {
            if (action == null || action.State == null)
                continue;

            if (!_states.TryGetValue(action.State, out ICreatureState candidateState))
                continue;

            // Не позволяем повторно выбрать завершённое текущее состояние.
            if (currentState != null &&
                currentState.IsFinished &&
                ReferenceEquals(candidateState, currentState))
            {
                continue;
            }

            float score = action.Evaluate(_context, currentState);

            if (score > bestScore)
            {
                bestScore = score;
                bestState = candidateState;
            }
        }

        return bestState;
    }
}