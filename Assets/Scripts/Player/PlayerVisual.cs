using UnityEngine;
using VContainer;

/// <summary>
/// Хранит логику отображения анимаций движения главного героя.
/// </summary>
public class PlayerVisual : MonoBehaviour
{
    [Inject] private IGameStateController _gameStateController;

    /// <summary>
    /// Аниматор для <see cref="Player"/>.
    /// </summary>
    private Animator _animator;

    /// <summary>
    /// Направление движения главного героя.
    /// </summary>
    private Vector2 _movementDirection;

    /// <summary>
    /// Последнее направление движения.
    /// </summary>
    private Vector2 _lastMovementDirection;

    private void Start()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (_gameStateController.CurrentState != GameState.Exploring)
        {
            if (_animator.GetBool("IsWalking"))
            {
                _animator.SetBool("IsWalking", false);
            }
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // Обновляем текущее направление движения
        _movementDirection = new Vector2(horizontal, vertical);

        // Проверяем, движется ли персонаж
        bool isWalking = _movementDirection != Vector2.zero;

        // Сохраняем последнее направление движения
        if (isWalking)
        {
            _lastMovementDirection = _movementDirection.normalized;
            _animator.SetFloat("Horizontal", _lastMovementDirection.x);
            _animator.SetFloat("Vertical", _lastMovementDirection.y);
        }

        // Устанавливаем параметры для аниматора
        if (_animator.GetBool("IsWalking") != isWalking)
        {
            _animator.SetBool("IsWalking", isWalking);
        }
    }

    public Vector2 FaceDirection => _lastMovementDirection;
}