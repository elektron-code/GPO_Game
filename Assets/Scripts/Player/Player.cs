using UnityEngine;
using System.Collections.Generic;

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
    /// Список всех объектов, с которыми игрок сейчас пересекается.
    /// </summary>
    private List<GameObject> _interactableObjects = new List<GameObject>();

    /// <summary>
    /// Возвращает флаг для передвижения персонажа.
    /// </summary>
    public bool IsWalking => _isWalking;

    private Vector2 inputVector;

    /// <summary>
    /// Компонент для передвижения.
    /// </summary> 
    private Rigidbody2D rb;

    public static Player Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        // Очистка от уничтоженных объектов (защита от null-ссылок)
        _interactableObjects.RemoveAll(obj => obj == null);

        // Получение и обработка движения
        inputVector = GameInput.Instance.GetMovementVector();
        HandleMovement();

        // Обработка взаимодействия
        if (IsInteractPressed() && _interactableObjects.Count > 0)
        {
            GameObject nearest = null;
            float minDistance = float.MaxValue;
            Vector2 playerPos = rb.position;

            foreach (GameObject obj in _interactableObjects)
            {
                if (obj == null) continue;

                float dist = Vector2.Distance(playerPos, obj.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    nearest = obj;
                }
            }

            if (nearest != null)
            {
                ObjectInteractionHandler.DestroyInteractableObject(nearest);
                _interactableObjects.Remove(nearest);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("GeneratedObject"))
        {
            if (!_interactableObjects.Contains(other.gameObject))
            {
                _interactableObjects.Add(other.gameObject);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("GeneratedObject"))
        {
            _interactableObjects.Remove(other.gameObject);
        }
    }

    private bool IsInteractPressed()
    {
        var interactAction = GameInput.Instance?.GetAction("Player", "Attack");
        return interactAction?.WasPressedThisFrame() == true;
    }

    private void HandleMovement()
    {
        inputVector = inputVector.normalized;
        rb.MovePosition(rb.position + inputVector * (_movingSpeed * Time.fixedDeltaTime));

        _isWalking = Mathf.Abs(inputVector.x) > _minMovingSpeed ||
                     Mathf.Abs(inputVector.y) > _minMovingSpeed;
    }
}