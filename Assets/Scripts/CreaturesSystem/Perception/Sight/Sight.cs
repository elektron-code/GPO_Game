using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Реализет зрение существ.
/// Обнаруживает объекты на которых есть Collider2D и Entity компоненты.
/// </summary>
public class Sight : IPerception
{
    private readonly Transform _origin;
    private readonly Entity _owner;
    private readonly IFacing _facing;
    private readonly float _radius;
    private readonly float _angle;

    private readonly List<PerceivedEntity> _entities = new();

    public IReadOnlyList<PerceivedEntity> Entities => _entities;

    public Sight(
        Transform origin,
        Entity owner,
        IFacing facing,
        float radius,
        float angle)
    {
        _origin = origin;
        _owner = owner;
        _facing = facing;
        _radius = radius;
        _angle = Mathf.Clamp(angle, 0f, 360f);
    }

    /// <summary>
    /// Проверяет, обнаружена ли указанная сущность
    /// хотя бы одним из сенсоров.
    /// </summary>
    public bool IsPerceived(Entity entity)
    {
        foreach (PerceivedEntity perceived in _entities)
        {
            if (perceived.Entity == entity)
                return true;
        }

        return false;
    }

    public void Tick()
    {
        _entities.Clear();

        if (_origin == null || _facing == null)
            return;

        // Находит коллайдеры в заданном радиусе
        Collider2D[] colliders = Physics2D.OverlapCircleAll(_origin.position, _radius);

        // HashSet чтобы не было дубликатов
        HashSet<Entity> foundEntities = new();

        foreach (Collider2D collider in colliders)
        {
            Entity entity = collider.GetComponentInParent<Entity>();

            if (entity == null || entity == _owner)
                continue;

            if (!foundEntities.Add(entity))
                continue;

            Vector2 targetPosition = entity.transform.position;
            Vector2 direction = targetPosition - (Vector2)_origin.position;
            float distance = direction.magnitude;

            if (distance > _radius)
                continue;

            if (distance > 0f &&
                _angle < 360f &&
                Vector2.Angle(_facing.Direction, direction) > _angle / 2f)
            {
                continue;
            }

            _entities.Add(new PerceivedEntity(entity, targetPosition, distance));
        }
    }
}
