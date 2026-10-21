using UnityEngine;

public interface ICreatureTargetProvider
{
    Entity Target { get; }

    bool HasTarget { get; }

    Vector2 TargetPosition { get; }

    void SetTarget(Entity target);
}