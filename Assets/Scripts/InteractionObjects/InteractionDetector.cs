using UnityEngine;
using VContainer;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    [Inject] private IGameInput _gameInput;
    [Inject] private IGameStateController _gameStateController;

    [Header("Settings")]
    [SerializeField] private float _interactionRadius = 1f;
    [SerializeField] private float _checkInterval = 0.1f;

    private IInteractable _currentTarget;
    private float _checkTimer = 0f;
    private bool _isInteractionEnabled = true;
    private Transform _playerTransform;

    // Буфер для результатов
    private Collider2D[] _hitsBuffer = new Collider2D[10];
    private ContactFilter2D _contactFilter;

    // Для оптимизации: кэшируем позицию игрока
    private Vector2 _playerPosition;

    private void Start()
    {
        // Настройка фильтра
        _contactFilter = new ContactFilter2D();
        _contactFilter.SetLayerMask(LayerMask.GetMask("Interactable"));
        _contactFilter.useLayerMask = true;
        _contactFilter.useTriggers = true;

        _playerTransform = transform;
    }

    private void OnEnable()
    {
        _gameInput.GetAction("Player", "Interact").performed += OnInteractPerformed;

        _gameInput.GetAction("Interaction", "Close").performed += OnClosePerformed;
    }

    private void OnDisable()
    {
        _gameInput.GetAction("Player", "Interact").performed -= OnInteractPerformed;

        _gameInput.GetAction("Interaction", "Close").performed -= OnClosePerformed;
    }

    private void Update()
    {
        _checkTimer += Time.deltaTime;
        if (_checkTimer <= _checkInterval) return;

        _checkTimer = 0f;

        if (_playerTransform == null) return;

        _playerPosition = _playerTransform.position;
        _isInteractionEnabled = IsInteractionAllowed();

        if (!_isInteractionEnabled) return;

        FindNearestInteractable();
    }

    private void FindNearestInteractable()
    {
        IInteractable nearest = null;
        float nearestDistance = float.MaxValue;

        // ✅ Используем OverlapCircle с ContactFilter2D
        int hitCount = Physics2D.OverlapCircle(
            _playerPosition,
            _interactionRadius,
            _contactFilter,
            _hitsBuffer
        );

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hit = _hitsBuffer[i];
            if (hit == null) continue;

            IInteractable interactable = hit.GetComponentInParent<IInteractable>();
            if (interactable == null) continue;
            if (!interactable.CanInteract()) continue;

            float distance = Vector2.Distance(_playerPosition, hit.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = interactable;
            }
        }

        if (_currentTarget != nearest)
        {
            UpdateTarget(nearest);
        }
    }

    private void UpdateTarget(IInteractable newTarget)
    {
        if (newTarget == _currentTarget) return;

        if (_currentTarget != null)
        {
            _currentTarget.StopInteract();
        }

        _currentTarget = newTarget;
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        if (!_isInteractionEnabled) return;
        if (_currentTarget == null) return;

        _currentTarget.Interact();
    }

    private void OnClosePerformed(InputAction.CallbackContext context)
    {
        if (_currentTarget != null)
        {
            _currentTarget.StopInteract();
            _currentTarget = null;
        }
    }

    private bool IsInteractionAllowed()
    {
        return _gameStateController.CurrentState == GameState.Exploring;
    }
}