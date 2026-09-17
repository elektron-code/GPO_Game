using UnityEngine;
using VContainer;

/// <summary>
/// Управляет передвижением персонажа.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Inject] private IGameInput _gameInput;
    [Inject] private ISFXPlayer _sfxPlayer;
    [Inject] private IGameStateController _gameStateController;

    /// <summary>
    /// Скорость игрока.
    /// </summary>
    [SerializeField] private float _movementSpeed = 4f;

    /// <summary>
    /// Минимальное движение игрока.
    /// </summary>
    private float _minMovingSpeed = 0.1f;

    [Header("Sound Settings")]
    [SerializeField] private string _footstepSoundId = "PlayerSteps";

    /// <summary>
    /// Ссылка на активный AudioSource (воспроизводит звук шагов).
    /// </summary>
    private AudioSource _footstepSource;

    /// <summary>
    /// Флаг на движение.
    /// </summary>
    private bool _isWalking = false;

    /// <summary>
    /// Вектор передвижения.
    /// </summary>
    private Vector2 _inputVector;

    /// <summary>
    /// Компонент для передвижения.
    /// </summary> 
    private Rigidbody2D _rb;

    /// <summary>
    /// Событие изменения состояния ходьбы.
    /// </summary>
    public event System.Action<bool> OnWalkingStateChanged;

    /// <summary>
    /// Событие изменения направления движения.
    /// </summary>
    public event System.Action<Vector2> OnMovementDirectionChanged;

    /// <summary>
    /// Получает текущее направление движения.
    /// </summary>
    public Vector2 CurrentDirection => _inputVector.normalized;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (_gameStateController.CurrentState != GameState.Exploring)
        {
            if (_isWalking)
            {
                _isWalking = false;
                HandleFootstepSound();
            }
            return;
        }

        // Получаем вектор ввода
        _inputVector = _gameInput.GetMovementVector();

        // Обрабатываем движение
        HandleMovement();
    }

    /// <summary>
    /// Реализует движение игрока.
    /// </summary>
    private void HandleMovement()
    {
        // Нормализация вектора
        _inputVector = _inputVector.normalized;

        // Реализация передвижения
        _rb.MovePosition(_rb.position + _inputVector * (_movementSpeed * Time.deltaTime));

        // Проверяем движение
        bool wasWalking = _isWalking;
        _isWalking = Mathf.Abs(_inputVector.x) > _minMovingSpeed ||
                     Mathf.Abs(_inputVector.y) > _minMovingSpeed;

        HandleFootstepSound();

        // Уведомляем об изменении состояния
        if (wasWalking != _isWalking)
        {
            OnWalkingStateChanged?.Invoke(_isWalking);
        }

        // Уведомляем об изменении направления (если есть движение)
        if (_isWalking)
        {
            OnMovementDirectionChanged?.Invoke(_inputVector);
        }
    }

    private void HandleFootstepSound()
    {
        if (_isWalking)
        {
            // Если звук ещё не создан или остановлен — создаём
            if (_footstepSource == null || !_footstepSource.isPlaying)
            {
                _footstepSource = _sfxPlayer.PlayLoopingSFX(_footstepSoundId, transform);
            }
        }
        else
        {
            // Останавливаем звук шагов
            if (_footstepSource != null)
            {
                _sfxPlayer.StopLoopingSFX(_footstepSource);
                _footstepSource = null;
            }
        }
    }

    private void OnDestroy()
    {
        // Останавливаем звук при уничтожении
        if (_footstepSource != null)
        {
            _sfxPlayer.StopLoopingSFX(_footstepSource);
            _footstepSource = null;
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
