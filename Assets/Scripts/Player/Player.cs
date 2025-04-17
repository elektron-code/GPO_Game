using UnityEngine;

/// <summary>
/// Хранит механики игрока.
/// </summary>
public class Player : MonoBehaviour
{
    /// <summary>
    /// Скорость игрока.
    /// </summary>
    [SerializeField] private float _movingSpeed = 18f;

    private float _minMovingSpeed = 0.1f;

    private bool _isWalking = false;

    Vector2 inputVector;

    /// <summary>
    /// Компонент для передвижения.
    /// </summary>
    private Rigidbody2D rb;

    public static Player Instance { get; private set; }

    private void Awake()
    {
        Instance = this;

        // Инициализация компонента Rigidbody.
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Инициализация вектора передвижения
        inputVector = GameInput.Instance.GetMovementVector();
    }

    private void FixedUpdate()
    {
       HandleMovement();
    }

    private void HandleMovement()
    {
        // Нормализация вектора
        inputVector = inputVector.normalized;

        // Реализация передвижения
        rb.MovePosition(rb.position + inputVector * (_movingSpeed * Time.deltaTime));

        if (Mathf.Abs(inputVector.x) > _minMovingSpeed || 
            Mathf.Abs(inputVector.y) > _minMovingSpeed)
        {
            _isWalking = true;
        }
        else
        {
            _isWalking = false;
        }
    }

    public bool IsWalking()
    {
        return _isWalking;
    }
}
