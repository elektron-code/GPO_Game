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


    private void Awake()
    {
        // Инициализация компонента Rigidbody.
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Атака игрока в зависимости какой оружие выбрано
        GameInput.Instance.OnPlayerAttack += Player_OnPlayerAttack;
    }

    private void Player_OnPlayerAttack(object sender, System.EventArgs e)
    {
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
    }
}
