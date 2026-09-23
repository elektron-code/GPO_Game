using UnityEngine;

/// <summary>
/// Предоставляет AI информацию о текущей цели.
///
/// На первом этапе это простая абстракция, позволяющая тестировать
/// преследование без полноценной системы восприятия.
///
/// В дальнейшем реализация может получать цель через Perception,
/// Relations и Target Selection, при этом ChaseState не изменится.
/// </summary>
public interface ICreatureTargetProvider
{
    bool HasTarget { get; }

    Vector2 TargetPosition { get; }
}