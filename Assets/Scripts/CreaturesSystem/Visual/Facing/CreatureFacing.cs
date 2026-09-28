using System;
using UnityEngine;

/// <summary>
/// Отвечает за текущее направление взгляда существа 
/// для корректного отображения визуальных компонентов.
/// </summary>
public class CreatureFacing : MonoBehaviour, IFacing
{
    [SerializeField]
    private Vector2 _defaultDirection = Vector2.down;

    private Vector2 _direction;

    public Vector2 Direction => _direction;

    public event Action<Vector2> OnDirectionChanged;

    private void Awake()
    {
        SetDirection(_defaultDirection);
    }

    public void SetDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude <= 0f)
            return;

        Vector2 normalizedDirection = direction.normalized;

        if (_direction == normalizedDirection)
            return;

        _direction = normalizedDirection;

        OnDirectionChanged?.Invoke(_direction);
    }
}