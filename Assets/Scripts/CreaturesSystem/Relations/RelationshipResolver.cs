/// <summary>
/// Определяет текущее отношение объекта в переданной сущности.
/// </summary>
public class RelationshipResolver
{
    private readonly RelationshipProfile _profile;

    public RelationshipResolver(RelationshipProfile profile)
    {
        _profile = profile;
    }

    /// <summary>
    /// Определяет отношение к переданному объекту.
    /// Отношения имеют приоритет:
    /// Enemy -> Ally -> Neutral -> Default.
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public Relation GetRelation(Entity entity)
    {
        if (_profile == null || entity == null)
            return Relation.Neutral;

        if (HasAnyTag(entity, _profile.EnemyTags)) // Враг
            return Relation.Enemy;

        if (HasAnyTag(entity, _profile.AllyTags)) // Союзник
            return Relation.Ally;

        if (HasAnyTag(entity, _profile.NeutralTags)) // Нейтрал
            return Relation.Neutral;

        return _profile.DefaultRelation;
    }

    private bool HasAnyTag(Entity entity,
        System.Collections.Generic.IReadOnlyList<EntityTag> tags)
    {
        foreach (EntityTag tag in tags)
        {
            if (entity.HasTag(tag))
                return true;
        }

        return false;
    }
}