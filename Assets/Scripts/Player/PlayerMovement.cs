using UnityEngine;
using VContainer;

/// <summary>
/// Управляет передвижением персонажа.
/// Реализует общий контракт IMovement.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour, IMovement
{
    [Inject] private IGameInput _gameInput;
    [Inject] private ISFXPlayer _sfxPlayer;
    [Inject] private IGameStateController _gameStateController;

    [SerializeField] private float _movementSpeed = 4f;

    private float _baseSpeed;
    private readonly float _minMovingSpeed = 0.1f;

    [Header("Sound Settings")]
    [SerializeField] private string _footstepSoundId = "PlayerSteps";

    private AudioSource _footstepSource;
    private bool _isWalking;
    private Vector2 _inputVector;
    private Rigidbody2D _rb;

    public event System.Action<bool> OnWalkingStateChanged;
    public event System.Action<Vector2> OnMovementDirectionChanged;

    public Vector2 CurrentDirection => _inputVector.normalized;

    public Vector2 Position => _rb.position;
    public Vector2 Velocity => _rb.linearVelocity;

    public float CurrentSpeed => _movementSpeed;
    public float BaseSpeed => _baseSpeed;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        Initialize(_movementSpeed);
    }

    private void FixedUpdate()
    {
        if (_gameStateController.CurrentState != GameState.Exploring)
        {
            Stop();
            return;
        }

        _inputVector = _gameInput.GetMovementVector();

        Move(_inputVector);
    }

    public void Initialize(float baseSpeed)
    {
        _baseSpeed = baseSpeed;
        _movementSpeed = baseSpeed;
    }

    public void Move(Vector2 direction)
    {
        _inputVector = direction.normalized;

        _rb.MovePosition(
            _rb.position +
            _inputVector * (_movementSpeed * Time.deltaTime)
        );

        bool wasWalking = _isWalking;

        _isWalking =
            Mathf.Abs(_inputVector.x) > _minMovingSpeed ||
            Mathf.Abs(_inputVector.y) > _minMovingSpeed;

        HandleFootstepSound();

        if (wasWalking != _isWalking)
        {
            OnWalkingStateChanged?.Invoke(_isWalking);
        }

        if (_isWalking)
        {
            OnMovementDirectionChanged?.Invoke(_inputVector);
        }
    }

    public void Stop()
    {
        bool wasWalking = _isWalking;

        _isWalking = false;
        _inputVector = Vector2.zero;

        HandleFootstepSound();

        if (wasWalking)
        {
            OnWalkingStateChanged?.Invoke(false);
        }
    }

    public void ModifyMovementSpeed(float value)
    {
        _movementSpeed += value;
    }

    public void ApplyImpulse(Vector2 direction, float force)
    {
        _rb.AddForce(
            direction.normalized * force,
            ForceMode2D.Impulse
        );
    }

    private void HandleFootstepSound()
    {
        if (_isWalking)
        {
            if (_footstepSource == null || !_footstepSource.isPlaying)
            {
                _footstepSource =
                    _sfxPlayer.PlayLoopingSFX(
                        _footstepSoundId,
                        transform
                    );
            }
        }
        else
        {
            if (_footstepSource != null)
            {
                _sfxPlayer.StopLoopingSFX(_footstepSource);
                _footstepSource = null;
            }
        }
    }

    private void OnDestroy()
    {
        if (_footstepSource != null)
        {
            _sfxPlayer.StopLoopingSFX(_footstepSource);
            _footstepSource = null;
        }
    }
}