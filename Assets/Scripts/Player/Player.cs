using System.Linq;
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
    /// Направление атаки по вертикали.
    /// </summary>
    private Vector2 _lastDirectionOffsetY;

    /// <summary>
    /// Направление атаки по горизонтали.
    /// </summary>
    private Vector2 _lastDirectionOffsetX;

    /// <summary>
    /// Флаг на атаку.
    /// </summary>
    //private bool _isAttacking = false;

    /// <summary>
    /// Звук шагов.
    /// </summary>
    [SerializeField] private AudioSource _stepsSound;

    /// <summary>
    /// Звук взмаха меча.
    /// </summary>
    [SerializeField] private AudioSource _swingSwordSound;

    /// <summary>
    /// Урон меча.
    /// </summary>
    [SerializeField] public int _damageAmount = 2;

    /// <summary>
    /// Вектор передвижения.
    /// </summary>
    Vector2 inputVector;

    /// <summary>
    /// Флаг, указывающий что персонаж атакует.
    /// </summary>
    public bool IsAttacking { get; set; } = false;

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
        _boxColider2D = GetComponent<BoxCollider2D>();
        _lastDirectionOffsetX = new Vector2(Mathf.Abs(_boxColider2D.offset.y), 
            Mathf.Abs(_boxColider2D.offset.x));
        _lastDirectionOffsetY = new Vector2(Mathf.Abs(_boxColider2D.offset.x),
            Mathf.Abs(_boxColider2D.offset.y));
    }

    private void Start()
    {
        // Атака игрока в зависимости какой оружие выбрано
        GameInput.Instance.OnPlayerAttack += Player_OnPlayerAttack;
        AttackColiderTurnOff();
    }

    private void FixedUpdate()
    {
        // Инициализация вектора передвижения
        inputVector = GameInput.Instance.GetMovementVector();
        HandleMovement();
        HandleFootsteps();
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
    /// Совершает атаку.
    /// </summary>
    public void Attack()
    {
        if (!_isWalking)
        {
            AttackColiderTurnOn();
            IsAttacking = true;
            if (!_stepsSound.isPlaying)
            {
                _swingSwordSound.Play();
            }
        }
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
    /// Воиспроизводит звуке шагов.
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
}