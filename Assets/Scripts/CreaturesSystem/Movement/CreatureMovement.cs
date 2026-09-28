using System;
using UnityEngine;


/// <summary>
/// Реализует перемещение существа через Rigidbody2D.
/// Также сообщает визуальным и другим системам об изменении направления.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class CreatureMovement : MonoBehaviour, IMovement
{
    private Rigidbody2D _rigidbody;

    private float _baseSpeed;
    private float _currentSpeed;

    public Vector2 Position => _rigidbody.position;
    public Vector2 Velocity => _rigidbody.linearVelocity;

    public float BaseSpeed => _baseSpeed;
    public float CurrentSpeed => _currentSpeed;

    public void Initialize(float baseSpeed)
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        _baseSpeed = baseSpeed;
        _currentSpeed = baseSpeed;
    }

    public void Move(Vector2 direction)
    {
        if (direction.sqrMagnitude <= 0f)
        {
            Stop();
            return;
        }

        Vector2 normalizedDirection = direction.normalized;

        _rigidbody.linearVelocity = normalizedDirection * _currentSpeed;
    }

    public void Stop()
    {
        _rigidbody.linearVelocity = Vector2.zero;
    }

    public void ModifyMovementSpeed(float value)
    {
        _currentSpeed = Mathf.Max(0f, _currentSpeed + value);
    }

    public void ApplyImpulse(Vector2 direction, float force)
    {
        if (direction.sqrMagnitude <= 0f || force <= 0f)
            return;

        _rigidbody.AddForce(
            direction.normalized * force,
            ForceMode2D.Impulse);
    }
}