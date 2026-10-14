using System;
using UnityEngine;

/// <summary>
/// Отвечает за текущее направление взгляда существа 
/// для корректного отображения зависимых от него компонентов.
/// </summary>
public class CreatureFacing : MonoBehaviour, IFacing
{
    [SerializeField]
    private Vector2 _defaultDirection = Vector2.down;

    [SerializeField, Min(1)]
    private int _directionCount = 8;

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

        float angle = Mathf.Atan2(direction.y, direction.x)
                      * Mathf.Rad2Deg;

        float angleStep = 360f / _directionCount;

        float snappedAngle =
            Mathf.Round(angle / angleStep) * angleStep;

        float radians = snappedAngle * Mathf.Deg2Rad;

        Vector2 snappedDirection = new Vector2(
            Mathf.Cos(radians),
            Mathf.Sin(radians)
        ).normalized;

        if ((_direction - snappedDirection).sqrMagnitude < 0.0001f)
            return;

        _direction = snappedDirection;

        OnDirectionChanged?.Invoke(_direction);
    }
}