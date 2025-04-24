using System;
using UnityEngine;

/// <summary>
/// Хранит логику отображения анимаций движения главного героя.
/// </summary>
public class PlayerVisual : MonoBehaviour
{
    private Animator _animator;

    private SpriteRenderer _spriteRenderer;

    /// <summary>
    /// Направление движения главного героя.
    /// </summary>
    private Vector2 _movementDirection;

    /// <summary>
    /// Последнее направление движения.
    /// По умолчанию начальное направление - вправо.
    /// </summary>
    private Vector2 _lastMovementDirection = Vector2.right;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Получаем движение по осям
        _movementDirection.x = Input.GetAxisRaw("Horizontal");
        _movementDirection.y = Input.GetAxisRaw("Vertical");

        // Обновляем анимацию
        UpdateAnimation();
    }

    /// <summary>
    /// Отображает анимацию персонажа при движении.
    /// </summary>
    private void UpdateAnimation()
    {
        if (_movementDirection != Vector2.zero)
        {
            _lastMovementDirection = _movementDirection;

            // Если есть движение по X — всегда приоритет на горизонтальное движение
            if (_movementDirection.x != 0)
            {
                // Горизонтальная анимация
                _animator.Play("Walking");

                // Отражаем спрайт, если идём влево
                _spriteRenderer.flipX = _movementDirection.x < 0;
            }
            // Если движение только по Y (нет X)
            else if (_movementDirection.y > 0)
            {
                _animator.Play("WalkingUp");
            }
            else if (_movementDirection.y < 0)
            {
                _animator.Play("WalkingDown");
            }
        }
        else
        {
            // Персонаж стоит — играем idle в ту сторону, куда шёл последний раз
            if (_lastMovementDirection.x != 0)
            {
                _animator.Play("Idle");
                _spriteRenderer.flipX = _lastMovementDirection.x < 0;
            }
            else if (_lastMovementDirection.y > 0)
            {
                _animator.Play("IdleUp");
            }
            else if (_lastMovementDirection.y < 0)
            {
                _animator.Play("IdleDown");
            }
        }
    }
}
