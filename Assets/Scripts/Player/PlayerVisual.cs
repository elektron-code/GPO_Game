using UnityEngine;

/// <summary>
/// Хранит логику отображения анимаций движения главного героя.
/// </summary>
public class PlayerVisual : MonoBehaviour
{
    /// <summary>
    /// Аниматор для <see cref="Player"/>.
    /// </summary>
    private Animator _animator;

    /// <summary>
    /// Направление движения главного героя.
    /// </summary>
    private Vector2 _movementDirection;

    /// <summary>
    /// Триггер для атаки.
    /// </summary>
    private const string _attackTrigger = "Attack";

    /// <summary>
    /// Шаг атаки.
    /// </summary>
    private int _attackStep = 0;

    /// <summary>
    /// Последнее направление движения.
    /// </summary>
    private Vector2 _lastMovementDirection;

    /// <summary>
    /// Время с последней атаки.
    /// </summary>
    private float _timeSinceLastAttack;

    /// <summary>
    /// Максимальное время для комбо.
    /// </summary>
    private float _comboMaxDelay = 2f;

    /// <summary>
    /// Объект <see cref="Player"/>.
    /// </summary>
    [SerializeField] private Player _player;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        GameInput.Instance.OnPlayerAttack += GameInput_OnPlayerAttack;
    }

    private void GameInput_OnPlayerAttack(object sender, System.EventArgs e)
    {
        if (Time.timeScale == 0) return;
        StartAttack();
    }

    private void Update()
    {
        if (Time.timeScale == 0) return; // ДОБАВИТЬ ЭТУ ПРОВЕРКУ

        _timeSinceLastAttack += Time.deltaTime;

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
        _animator.SetBool("IsWalking", isWalking);
    }

    /// <summary>
    /// Запускает анимацию атаки.
    /// </summary>
    private void StartAttack()
    {
        _animator.SetInteger("AttackStep", _attackStep);
        _player.IsAttacking = true;
        _animator.SetTrigger(_attackTrigger);
        if (_timeSinceLastAttack > _comboMaxDelay)
        {
            _animator.SetInteger("AttackStep", 0);
        }
        // Останавливаем движение во время атаки
        _animator.SetBool("IsWalking", false);
    }

    /// <summary>
    /// Событие, вызываемое в конце анимации атаки.
    /// </summary>
    public void OnAttackAnimationEnd()
    {
        _player.SetAttacking(false);
    }

    /// <summary>
    /// Событие, вызываемое в начале анимации атаки.
    /// </summary>
    public void OnAttackAnimationStart()
    {
        _player.AttackColiderTurnOn();
    }
}