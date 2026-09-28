using System;
using UnityEngine;

/// <summary>
/// Абстракция системы передвижения.
/// Любой объект (игрок, существо, NPC) может использовать любую реализацию.
/// Эффекты (зелья, взрывы) работают через этот интерфейс и не знают,
/// кто именно двигается — Player или Creature.
/// </summary>
public interface IMovement
{
    Vector2 Position { get; }
    Vector2 Velocity { get; }
    float CurrentSpeed { get; }       // Текущая скорость (с учётом модификаторов)
    float BaseSpeed { get; }          // Базовая скорость (без модификаторов)

    void Initialize(float baseSpeed);

    void Move(Vector2 direction);
    void Stop();

    void ModifyMovementSpeed(float value); // Если модификаторы скорости станут сложнее - изменить реализацию

    void ApplyImpulse(Vector2 direction, float force);
}