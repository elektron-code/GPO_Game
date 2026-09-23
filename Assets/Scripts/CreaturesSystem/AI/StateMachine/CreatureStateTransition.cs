/// <summary>
/// Описывает один возможный переход между состояниями.
///
/// Переход связывает условие с целевым состоянием:
///
///     Condition → Target State
///
/// Сам переход не выполняется автоматически. Он только предоставляет
/// информацию о том, можно ли сейчас перейти в указанное состояние.
/// </summary>
public class CreatureStateTransition
{
    private readonly ICreatureStateCondition _condition;
    private readonly ICreatureState _targetState;

    public CreatureStateTransition(ICreatureStateCondition condition, ICreatureState targetState)
    {
        _condition = condition;
        _targetState = targetState;
    }

    public bool CanTransition()
    {
        return _condition.IsMet();
    }

    public ICreatureState TargetState => _targetState;
}
