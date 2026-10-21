using UnityEngine;

/// <summary>
/// Предоставляет системам объект типа Entity для взаимодействия.
/// </summary>
public class EntityTargetProvider : ICreatureTargetProvider
{
    private Entity _target;

    public Entity Target => _target != null && _target.gameObject.activeInHierarchy  ? _target : null;

    public bool HasTarget => Target != null;

    public Vector2 TargetPosition =>
        HasTarget ? (Vector2)Target.transform.position : default;

    public void SetTarget(Entity target)
    {
        _target = target;
    }
}