using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Описывает отношения конкретного существа к заданным тегам объектов.
/// </summary>
[CreateAssetMenu(
    fileName = "RelationshipProfile",
    menuName = "Creatures/Relationship Profile")]
public class RelationshipProfile : ScriptableObject
{
    [SerializeField]
    private List<EntityTag> _allyTags = new();

    [SerializeField]
    private List<EntityTag> _enemyTags = new();

    [SerializeField]
    private List<EntityTag> _neutralTags = new();

    [SerializeField]
    private Relation _defaultRelation = Relation.Neutral;

    public Relation DefaultRelation => _defaultRelation;

    public IReadOnlyList<EntityTag> AllyTags => _allyTags;
    public IReadOnlyList<EntityTag> EnemyTags => _enemyTags;
    public IReadOnlyList<EntityTag> NeutralTags => _neutralTags;
}