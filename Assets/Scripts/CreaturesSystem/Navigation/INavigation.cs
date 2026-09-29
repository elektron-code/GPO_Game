using UnityEngine;

/// <summary>
/// Определяет маршрут существа к заданной точке.
/// Не отвечает непосредственно за физическое перемещение существа.
/// </summary>
public interface INavigation
{
    bool IsPathPending { get; }
    bool HasPath { get; }
    bool HasReachedDestination { get; }

    Vector2 Direction { get; }

    bool IsReachable(Vector2 position);
    void Initialize(IMovement movement);
    bool SetDestination(Vector2 destination);
    void Stop();
}