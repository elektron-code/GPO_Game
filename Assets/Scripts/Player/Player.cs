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

    /// <summary>
    /// Коллайдер меча.
    /// </summary>
    private BoxCollider2D _boxColider2D;

    /// <summary>
    /// Минимальное движение игрока.
    /// </summary>
    private float _minMovingSpeed = 0.1f;

    /// <summary>
    /// Флаг на движение.
    /// </summary>
    private bool _isWalking = false;

    /// <summary>
    /// Координаты коллайдера по вертикали.
    /// </summary>
    private Vector2 _lastDirectionOffsetY;

    /// <summary>
    /// Координаты коллайдера по горизонтали.
    /// </summary>
    private Vector2 _lastDirectionOffsetX;

    /// <summary>
    /// Звук шагов.
    /// </summary>
    [SerializeField] private AudioSource _stepsSound;

    /// <summary>
    /// Звук взмаха меча.
    /// </summary>
    [SerializeField] private AudioSource _swingSwordSound;

    /// <summary>
    /// Вектор передвижения.
    /// </summary>
    private Vector2 inputVector;

    /// <summary>
    /// Компонент для передвижения.
    /// </summary> 
    private Rigidbody2D rb;

    /// <summary>
    /// Флаг, указывающий что персонаж атакует.
    /// </summary>
    public bool IsAttacking { get; set; } = false;

    /// <summary>
    /// Ссылка на экземпляр <see cref="Player"/>.
    /// </summary>
    public static Player Instance { get; private set; }

    /// <summary>
    /// Урон меча.
    /// </summary>
    [SerializeField] public int _damageAmount = 2;

    

    private void Awake()
    {
        Instance = this;

        // Инициализация компонента Rigidbody.
        rb = GetComponent<Rigidbody2D>();
        _boxColider2D = GetComponent<BoxCollider2D>();
        // Координаты коллайдера относительно игрока по горизонтали
        _lastDirectionOffsetX = new Vector2(Mathf.Abs(_boxColider2D.offset.y), 
            Mathf.Abs(_boxColider2D.offset.x));
        // Координаты коллайдера относительно игрока по вертикали
        _lastDirectionOffsetY = new Vector2(Mathf.Abs(_boxColider2D.offset.x),
            Mathf.Abs(_boxColider2D.offset.y));
    }

    private void Start()
    {
        GameInput.Instance.OnPlayerAttack += Player_OnPlayerAttack;
        AttackColiderTurnOff();
    }

    private void FixedUpdate()
    {
        if (Time.timeScale == 0) return;
        // Инициализация вектора передвижения
        inputVector = GameInput.Instance.GetMovementVector();
        HandleMovement();
        HandleFootsteps();
    }

    private void Update()
    {
        // Управление состоянием игрового ввода
        if (Time.timeScale == 0)
        {
            GameInput.Instance.SetPlayerGameplayInputEnabled(false);
            // Останавливаем звук шагов при паузе
            if (_stepsSound.isPlaying)
            {
                _stepsSound.Stop();
            }
        }
        else
        {
            GameInput.Instance.SetPlayerGameplayInputEnabled(true);
        }
    }

    /// <summary>
    /// Реализует движение игрока.
    /// </summary>
    private void HandleMovement()
    {
        // Нормализация вектора
        inputVector = inputVector.normalized;

        // Реализация передвижения
        rb.MovePosition(rb.position + inputVector * (_movingSpeed * Time.deltaTime));

        // Проверяем движение
        if (Mathf.Abs(inputVector.x) > _minMovingSpeed ||
            Mathf.Abs(inputVector.y) > _minMovingSpeed)
        {
            _isWalking = true;
        }
        else
        {
            _isWalking = false;
        }

        UpdateSwordColliderDirection();
    }


    private void Player_OnPlayerAttack(object sender, System.EventArgs e)
    {
        if (!IsAttacking)
        {
            Attack();
        }
    }

    /// <summary>
    /// Воспроизводит звук шагов.
    /// </summary>
    private void HandleFootsteps()
    {
        if (_isWalking)
        {
            if (!_stepsSound.isPlaying)
            {
                _stepsSound.Play();
            }
        }
        else
        {
            if (_stepsSound.isPlaying)
            {
                _stepsSound.Stop();
            }
        }
    }

    /// <summary>
    /// Изменение положения коллайдера.
    /// </summary>
    private void UpdateSwordColliderDirection()
    {
        Vector2 offset = _boxColider2D.offset;

        if (Mathf.Abs(inputVector.y) > _minMovingSpeed)
        {
            offset = new Vector2(_lastDirectionOffsetY.x,
                Mathf.Sign(inputVector.y) * _lastDirectionOffsetY.y);
        }
        else if (Mathf.Abs(inputVector.x) > _minMovingSpeed)
        {
            offset = new Vector2(Mathf.Sign(inputVector.x) * _lastDirectionOffsetX.x,
                _lastDirectionOffsetX.y);
        }

        _boxColider2D.offset = offset;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out EnemyEntity enemyEntity))
        {
            enemyEntity.TakeDamage(_damageAmount);
        }
    }

    /// <summary>
    /// Совершает атаку.
    /// </summary>
    public void Attack()
    {
        AttackColiderTurnOn();
        IsAttacking = true;

        // Останавливаем текущее воспроизведение и запускаем заново
        _swingSwordSound.Stop();
        _swingSwordSound.Play();
    }

    /// <summary>
    /// Отключение коллайдера после анимации.
    /// </summary>
    /// <param name="isAttacking">Флаг для атаки.</param>
    public void SetAttacking(bool isAttacking)
    {
        IsAttacking = isAttacking;
        if (!isAttacking)
        {
            AttackColiderTurnOff();
        }
    }

    /// <summary>
    /// Отключает коллайдер.
    /// </summary>
    public void AttackColiderTurnOff()
    {
        _boxColider2D.enabled = false;
    }

    /// <summary>
    /// Включает коллайдер.
    /// </summary>
    public void AttackColiderTurnOn()
    {
        _boxColider2D.enabled = true;
    }
}