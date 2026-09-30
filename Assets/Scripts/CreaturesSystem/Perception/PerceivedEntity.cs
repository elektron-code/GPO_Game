using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Обнаруженная системой восприятия сущность.
/// </summary>
public class PerceivedEntity
{
    public Entity Entity { get; }
    public Vector2 Position { get; }
    public float Distance { get; }

    public IReadOnlyList<EntityTag> Tags => Entity.Tags;

    public PerceivedEntity(
        Entity entity,
        Vector2 position,
        float distance)
    {
        Entity = entity;
        Position = position;
        Distance = distance;
    }
}