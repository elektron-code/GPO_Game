using System;
using UnityEngine;


/// <summary>
/// Реализует перемещение существа через Rigidbody2D.
/// Также сообщает визуальным и другим системам об изменении направления.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class CreatureMovement : MonoBehaviour, ICreatureMovement
{
    private Rigidbody2D _rigidbody;
    private float _movementSpeed;
    private Vector2 _currentDirection;

    public Vector2 Position => _rigidbody.position;
    public Vector2 Velocity => _rigidbody.linearVelocity;

    public event Action<Vector2> OnDirectionChanged;

    public void Initialize(float movementSpeed)
    {
        _movementSpeed = movementSpeed;
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    public void Move(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0f)
        {
            Vector2 normalizedDirection = direction.normalized;

            if (_currentDirection != normalizedDirection)
            {
                _currentDirection = normalizedDirection;
                OnDirectionChanged?.Invoke(_currentDirection);
            }

            _rigidbody.linearVelocity = normalizedDirection * _movementSpeed;

            return;
        }

        Stop();
    }

    public void Stop()
    {
        _rigidbody.linearVelocity = Vector2.zero;
    }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }
}
