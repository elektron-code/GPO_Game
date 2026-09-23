/// <summary>
/// Проверяет, достигло ли существо цели патрулирования.
/// </summary>
public class PatrolFinishedCondition : ICreatureStateCondition
{
    private readonly PatrolState _state;

    public PatrolFinishedCondition(PatrolState state)
    {
        _state = state;
    }

    public bool IsMet()
    {
        return _state.HasReachedTarget;
    }
}