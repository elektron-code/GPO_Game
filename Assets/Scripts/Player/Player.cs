using UnityEngine;

/// <summary>
/// Хранит механики игрока.
/// </summary>
public class Player : MonoBehaviour
{
    /// <summary>
    /// Скорость игрока.
    /// </summary>
    [SerializeField] private float _movingSpeed = 4f;

    /// <summary>
    /// Компонент для передвижения.
    /// </summary>
    private Rigidbody2D rb;

    /// <summary>
    /// Изменяем координаты меча при изменении взгляда.
    /// </summary>
    public Transform swordTransform;

    /// <summary>
    /// Расположение меча относительно игрока.
    /// </summary>
    public Vector3 swordOffset = new Vector3(-0.5f, 0f, 0f);

    /// <summary>
    /// Направление движения.
    /// </summary>
    private Vector2 moveInput;

    /// <summary>
    /// Меч смотрит вверх по умолчанию.
    /// </summary>
    private Vector2 lastMoveDir = Vector2.up;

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
        // Инициализация компонента Rigidbody.
        rb = GetComponent<Rigidbody2D>();
        _stepsSound = GetComponent<AudioSource>();
    }

    private void Start()
    {
        // Атака игрока в зависимости какой оружие выбрано
        GameInput.Instance.OnPlayerAttack += Player_OnPlayerAttack;
    }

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
        // Берем текущее оружие и атакуем
        ActivateWeapon.Instance.GetActivateWeapon.Attack();
    }

    private void FixedUpdate()
    {
        // Инициализация вектора передвижения
        Vector2 inputVector = GameInput.Instance.GetMovementVector();

        // Нормализация вектора
        inputVector = inputVector.normalized;

        // Реализация передвижения
        rb.MovePosition(rb.position + inputVector * (_movingSpeed * Time.deltaTime));

        //Перемещение игрока
        transform.position += (Vector3)moveInput.normalized * _movingSpeed * Time.fixedDeltaTime;

        // Позиция меча — всегда смещён в направлении взгляда
        Vector3 rotatedOffset = Quaternion.Euler(0, 0, swordTransform.eulerAngles.z) * swordOffset;
        swordTransform.position = transform.position + rotatedOffset;
    }

    /// <summary>
    /// Управляет воспроизведением звука шагов.
    /// </summary>
    private void HandleFootstepSound()
    {
        bool wasMoving = isMoving;
        isMoving = moveInput != Vector2.zero;

        if (isMoving && !wasMoving)
        {
            if (!_stepsSound.isPlaying)
            {
                _stepsSound.Play();
            }
        }
        else if (!isMoving && wasMoving)
        {
            if (_stepsSound.isPlaying)
            {
                _stepsSound.Stop();
            }
        }
    }
}
