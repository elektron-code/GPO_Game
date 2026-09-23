/// <summary>
/// Проверяет отсутствие текущей цели у существа.
/// </summary>
public class TargetLostCondition : ICreatureStateCondition
{
    private readonly ICreatureTargetProvider _targetProvider;

    public TargetLostCondition(ICreatureTargetProvider targetProvider)
    {
        _targetProvider = targetProvider;
    }

    public bool IsMet()
    {
        return _targetProvider == null || !_targetProvider.HasTarget;
    }
}