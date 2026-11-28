using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Определяет текущее отношение существа к другим сущностям,
/// учитывая базовый профиль отношений и воспоминания.
/// </summary>
public class RelationshipResolver
{
    private const float AllyThreshold = 34f;
    private const float EnemyThreshold = -34f;

    private readonly RelationshipProfile _profile;
    private readonly CreatureMemory _memory;

    /// <summary>
    /// Создаёт resolver на основе профиля отношений и памяти существа.
    /// </summary>
    public RelationshipResolver(RelationshipProfile profile, CreatureMemory memory)
    {
        _profile = profile;
        _memory = memory;
    }

    /// <summary>
    /// Определяет итоговое отношение к переданной сущности.
    /// </summary>
    public Relation GetRelation(Entity entity)
    {
        if (entity == null)
            return Relation.Neutral;

        float score = GetBaseRelationScore(entity);

        if (_memory != null)
        {
            foreach (EntityTag tag in entity.Tags)
            {
                score += _memory.GetRelationshipImpact(tag);
            }
        }

        return ConvertScoreToRelation(
            Mathf.Clamp(score, -100f, 100f));
    }

    /// <summary>
    /// Возвращает числовую оценку базового отношения
    /// согласно RelationshipProfile.
    /// </summary>
    private float GetBaseRelationScore(Entity entity)
    {
        if (_profile == null)
            return 0f;

        if (HasAnyTag(entity, _profile.EnemyTags))
            return -100f;

        if (HasAnyTag(entity, _profile.AllyTags))
            return 100f;

        if (HasAnyTag(entity, _profile.NeutralTags))
            return 0f;

        return RelationToScore(_profile.DefaultRelation);
    }

    /// <summary>
    /// Преобразует базовое отношение в числовую оценку.
    /// </summary>
    private float RelationToScore(Relation relation)
    {
        return relation switch
        {
            Relation.Ally => 100f,
            Relation.Enemy => -100f,
            Relation.Neutral => 0f,
            _ => 0f
        };
    }

    /// <summary>
    /// Преобразует числовую оценку в итоговое отношение.
    /// </summary>
    private Relation ConvertScoreToRelation(float score)
    {
        if (score >= AllyThreshold)
            return Relation.Ally;

        if (score <= EnemyThreshold)
            return Relation.Enemy;

        return Relation.Neutral;
    }

    /// <summary>
    /// Проверяет, содержит ли сущность хотя бы один из указанных тегов.
    /// </summary>
    private bool HasAnyTag(Entity entity, IReadOnlyList<EntityTag> tags)
    {
        foreach (EntityTag tag in tags)
        {
            if (entity.HasTag(tag))
                return true;
        }

        return false;
    }
}