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

    /// <summary>
    /// Возвращает флаг для передвижения персонажа.
    /// </summary>
    public bool IsWalking
    {
        get
        {
            return _isWalking;
        }
    }
    public Vector3 swordOffset = new Vector3(-0.5f, 0f, 0f);

    Vector2 inputVector;

    /// <summary>
    /// Компонент для передвижения.
    /// </summary> 
    private Rigidbody2D rb;
    /// Меч смотрит вверх по умолчанию.
    /// </summary>
    private Vector2 lastMoveDir = Vector2.up;

    public static Player Instance { get; private set; }
    /// <summary>
    /// Звук ходьбы.
    /// </summary>
    private AudioSource _stepsSound;

    /// <summary>
    /// Флаг, указывающий, двигается ли игрок.
    /// </summary>
    private bool isMoving = false;


    private void Awake()
    {
        Instance = this;

        // Инициализация компонента Rigidbody.
        rb = GetComponent<Rigidbody2D>();
        _stepsSound = GetComponent<AudioSource>();
    }


    private void FixedUpdate()
    void Update()
    {
        // Чтение нажатий клавиш
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        // Управление звуком ходьбы
        HandleFootstepSound();

        // Если есть движение, обновляем направление взгляда
        if (moveInput != Vector2.zero)
        {
            lastMoveDir = moveInput.normalized;
            float angle = Mathf.Atan2(lastMoveDir.y, lastMoveDir.x) * Mathf.Rad2Deg - 90f;
            swordTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

    }

    private void Player_OnPlayerAttack(object sender, System.EventArgs e)
    {
        // Инициализация вектора передвижения
        inputVector = GameInput.Instance.GetMovementVector();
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
}