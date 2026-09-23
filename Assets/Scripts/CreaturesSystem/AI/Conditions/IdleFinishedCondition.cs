/// <summary>
/// Условие, срабатывающее после завершения IdleState.
/// </summary>
public class IdleFinishedCondition : ICreatureStateCondition
{
    private readonly IdleState _state;

    public IdleFinishedCondition(IdleState state)
    {
        _state = state;
    }

    public bool IsMet()
    {
        return _state.HasFinished;
    }
}