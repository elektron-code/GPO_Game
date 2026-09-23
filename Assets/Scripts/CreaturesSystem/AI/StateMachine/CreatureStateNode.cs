using System.Collections.Generic;

/// <summary>
/// Runtime-представление состояния вместе с его переходами.
///
/// Node объединяет само состояние и список переходов, доступных
/// из этого состояния.
/// </summary>
public class CreatureStateNode
{
    private readonly ICreatureState _state;
    private readonly List<CreatureStateTransition> _transitions;

    public CreatureStateNode(ICreatureState state, IEnumerable<CreatureStateTransition> transitions)
    {
        _state = state;
        _transitions = new List<CreatureStateTransition>(transitions);
    }

    public ICreatureState State => _state;

    /// <summary>
    /// Возвращает первое состояние, переход в которое разрешён
    /// текущими условиями.
    ///
    /// Порядок переходов имеет значение: если одновременно выполнено
    /// несколько условий, будет выбран первый подходящий переход.
    ///
    /// В дальнейшем здесь можно заменить простую приоритетную модель
    /// на Utility AI или другую систему выбора решений.
    /// </summary>
    public ICreatureState GetTriggeredTransition()
    {
        foreach (CreatureStateTransition transition in _transitions)
        {
            if (transition.CanTransition())
            {
                return transition.TargetState;
            }
        }

        return null;
    }
}
