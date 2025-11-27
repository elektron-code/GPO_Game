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

    private GameObject _currentInteractable = null;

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


    private void FixedUpdate()
    {
        // Инициализация вектора передвижения
        inputVector = GameInput.Instance.GetMovementVector();
        HandleMovement();

        if (IsInteractPressed() && _currentInteractable != null)
        {
            ObjectInteractionHandler.DestroyInteractableObject(_currentInteractable);
            _currentInteractable = null; // сбрасываем, чтобы не удалять дважды
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("GeneratedObject"))
        {
            _currentInteractable = other.gameObject;
            // Можно включить подсказку: "Нажмите E"
        }
    }

    // Когда игрок выходит из триггера
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == _currentInteractable)
        {
            _currentInteractable = null;
            // Можно выключить подсказку
        }
    }


    private bool IsInteractPressed()
    {
        var interactAction = GameInput.Instance?.GetAction("Player", "Attack");
        return interactAction?.WasPressedThisFrame() == true;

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