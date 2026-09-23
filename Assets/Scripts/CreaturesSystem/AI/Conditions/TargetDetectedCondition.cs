/// <summary>
/// Проверяет наличие текущей цели.
///
/// Сейчас использует ICreatureTargetProvider, но в дальнейшем этот
/// источник может быть связан с полноценной системой восприятия,
/// отношений и выбора целей.
/// </summary>
public class TargetDetectedCondition : ICreatureStateCondition
{
    private readonly ICreatureTargetProvider _targetProvider;

    public TargetDetectedCondition(ICreatureTargetProvider targetProvider)
    {
        _targetProvider = targetProvider;
    }

    public bool IsMet()
    {
        return _targetProvider.HasTarget;
    }
}
