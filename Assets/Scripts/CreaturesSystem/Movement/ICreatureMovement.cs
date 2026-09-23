using System;
using UnityEngine;

/// <summary>
/// Абстракция перемещения существа.
///
/// AI работает только с этим интерфейсом и не знает, каким способом
/// физически перемещается существо. Благодаря этому реализацию можно
/// заменить без изменения состояний поведения.
/// </summary>
public interface ICreatureMovement
{
    Vector2 Position { get; }

    Vector2 Velocity { get; }

    event Action<Vector2> OnDirectionChanged;

    void Initialize(float movementSpeed);

    void Move(Vector2 direction);

    void Stop();
}