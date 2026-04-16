using UnityEngine;

/// <summary>
/// Управляет передвижением персонажа.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    /// <summary>
    /// Скорость игрока.
    /// </summary>
    [SerializeField] private float _movementSpeed = 4f;

    /// <summary>
    /// Минимальное движение игрока.
    /// </summary>
    private float _minMovingSpeed = 0.1f;

    /// <summary>
    /// Флаг на движение.
    /// </summary>
    private bool _isWalking = false;

    /// <summary>
    /// Вектор передвижения.
    /// </summary>
    private Vector2 inputVector;

    /// <summary>
    /// Компонент для передвижения.
    /// </summary> 
    private Rigidbody2D rb;

    /// <summary>
    /// Событие изменения состояния ходьбы.
    /// </summary>
    public event System.Action<bool> OnWalkingStateChanged;

    /// <summary>
    /// Событие изменения направления движения.
    /// </summary>
    public event System.Action<Vector2> OnMovementDirectionChanged;

    /// <summary>
    /// Получает состояние ходьбы.
    /// </summary>
    public bool IsWalking => _isWalking;

    /// <summary>
    /// Получает текущее направление движения.
    /// </summary>
    public Vector2 CurrentDirection => inputVector.normalized;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (Time.timeScale == 0) return;

        // Получаем вектор ввода
        inputVector = GameInput.Instance.GetMovementVector();

        // Обрабатываем движение
        HandleMovement();
    }

    /// <summary>
    /// Реализует движение игрока.
    /// </summary>
    private void HandleMovement()
    {
        // Нормализация вектора
        inputVector = inputVector.normalized;

        // Реализация передвижения
        rb.MovePosition(rb.position + inputVector * (_movementSpeed * Time.deltaTime));

        // Проверяем движение
        bool wasWalking = _isWalking;
        _isWalking = Mathf.Abs(inputVector.x) > _minMovingSpeed ||
                     Mathf.Abs(inputVector.y) > _minMovingSpeed;

        // Уведомляем об изменении состояния
        if (wasWalking != _isWalking)
        {
            OnWalkingStateChanged?.Invoke(_isWalking);
        }

        // Уведомляем об изменении направления (если есть движение)
        if (_isWalking)
        {
            OnMovementDirectionChanged?.Invoke(inputVector);
        }
    }

    /// <summary>
    /// Добвляет к скорости передвижения переданное значение.
    /// </summary>
    /// <param name="speed"></param>
    public void ModifyMovementSpeed(float speed)
    {
        _movementSpeed += speed;
    }
}
