using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Хранит механики игрока.
/// </summary>
public class Player : MonoBehaviour
{
    /// <summary>
    /// Коллайдер меча.
    /// </summary>
    private BoxCollider2D _boxColider2D;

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
    /// Компонент для передвижения персонажа.
    /// </summary>
    private PlayerMovement _playerMovement;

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

    /// <summary>
    /// Список всех объектов, с которыми игрок сейчас пересекается.
    /// </summary>
    private List<GameObject> _interactableObjects = new List<GameObject>();


    private void Awake()
    {
        Instance = this;

        _playerMovement = GetComponent<PlayerMovement>();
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

        // Подписываемся на события движения
        if (_playerMovement != null)
        {
            _playerMovement.OnWalkingStateChanged += HandleFootsteps;
            _playerMovement.OnMovementDirectionChanged += UpdateSwordColliderDirection;
        }
    }

    private void FixedUpdate()
    {
        if (Time.timeScale == 0) return;

        // Очистка от уничтоженных объектов (защита от null-ссылок)
        _interactableObjects.RemoveAll(obj => obj == null);

        // Обработка взаимодействия
        if (IsInteractPressed() && _interactableObjects.Count > 0)
        {
            GameObject nearest = null;
            float minDistance = float.MaxValue;
            Vector2 playerPos = transform.position;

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
    private void HandleFootsteps(bool isWalking)
    {
        if (isWalking)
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
    private void UpdateSwordColliderDirection(Vector2 direction)
    {
        Vector2 offset = _boxColider2D.offset;
        float minMovingSpeed = 0.1f;

        if (Mathf.Abs(direction.y) > minMovingSpeed)
        {
            offset = new Vector2(_lastDirectionOffsetY.x,
                Mathf.Sign(direction.y) * _lastDirectionOffsetY.y);
        }
        else if (Mathf.Abs(direction.x) > minMovingSpeed)
        {
            offset = new Vector2(Mathf.Sign(direction.x) * _lastDirectionOffsetX.x,
                _lastDirectionOffsetX.y);
        }

        _boxColider2D.offset = offset;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform.TryGetComponent(out EnemyEntity enemyEntity))
        {
            enemyEntity.TakeDamage(_damageAmount);
        }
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