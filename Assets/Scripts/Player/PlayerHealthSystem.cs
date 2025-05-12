using UnityEngine;

/// <summary>
/// Система здоровья игрока.
/// </summary>
public class PlayerHealthSystem : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _currentHealth; 

    private float _invincibleCooldown = 1f;

    public float InvincibleTimer = 0f;
    public bool IsInvincible = false;

    public HealthBar HealthBar;

    /// <summary>
    /// Возвращает и задает текущее здоровье.
    /// </summary>
    public int CurrentHealth
    {
        get
        {
            return _currentHealth;
        }
        private set
        {
            if (_currentHealth != value)
            {
                _currentHealth = value;
            }
        }
    }

    private void Start()
    {
        CurrentHealth = _maxHealth;
        HealthBar.SetMaxHealth(_maxHealth);
    }

    private void FixedUpdate()
    {
        CooldownDamage();
    }

    private void Update()
    {
        // Получение 20 ед. урона на пробел
        if (Input.GetKeyDown(KeyCode.Space) && !IsInvincible)
        {
            TakeDamage(20);
        }
        // Восстановление фулл хп на R
        if (Input.GetKeyDown(KeyCode.R))
        {
            CurrentHealth = _maxHealth;
            HealthBar.UpdateHealth(CurrentHealth);
        }
    }

    /// <summary>
    /// Откат неуязвимости.
    /// </summary>
    private void CooldownDamage()
    {
        if (IsInvincible)
        {
            InvincibleTimer -= Time.deltaTime;

            if (InvincibleTimer <= 0)
            {
                IsInvincible = false;
            }
        }
    }

    /// <summary>
    /// Функция, вызываемая при смерти.
    /// </summary>
    private void Die()
    {
        Debug.Log("Player died!");
    }

    /// <summary>
    /// Получение урона.
    /// </summary>
    /// <param name="damage"></param>
    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        HealthBar.UpdateHealth(CurrentHealth);

        if (CurrentHealth <= 0)
        {
            Die();
        }

        IsInvincible = true;
        InvincibleTimer = _invincibleCooldown;
    }
}