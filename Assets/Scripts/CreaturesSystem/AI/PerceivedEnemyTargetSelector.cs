/// <summary>
/// Временная заглушка Decision Making системы для проверки системы восприятия.
/// Предоставляет лишь простой алгоритм выбора ближайшей цели.
/// </summary>
public class PerceivedEnemyTargetSelector
{
    private readonly IPerception _perception;
    private readonly RelationshipResolver _relationshipResolver;
    private readonly ICreatureTargetProvider _targetProvider;

    public PerceivedEnemyTargetSelector(
        IPerception perception,
        RelationshipResolver relationshipResolver,
        ICreatureTargetProvider targetProvider)
    {
        _perception = perception;
        _relationshipResolver = relationshipResolver;
        _targetProvider = targetProvider;
    }

    public void Tick()
    {
        Entity nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        foreach (PerceivedEntity perceived in _perception.Entities)
        {
            if (perceived.Entity == null)
                continue;

            Relation relation =
                _relationshipResolver.GetRelation(perceived.Entity);

            if (relation != Relation.Enemy)
                continue;

            if (perceived.Distance >= nearestDistance)
                continue;

            nearestDistance = perceived.Distance;
            nearestEnemy = perceived.Entity;
        }

        _targetProvider.SetTarget(nearestEnemy);
    }
}