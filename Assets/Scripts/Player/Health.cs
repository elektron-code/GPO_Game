using UnityEngine;

/// <summary>
/// Система здоровья игрока.
/// </summary>
public class Health : MonoBehaviour
{
    /// <summary>
    /// Значение максимального здоровья.
    /// </summary>
    [SerializeField] private float _maxHealth = 100;

    /// <summary>
    /// Значение текущего здоровья.
    /// </summary>
    [SerializeField] private float _currentHealth;

    /// <summary>
    /// Объём восстанавливаемого здоровья с течением времени.
    /// </summary>
    [SerializeField] private float _healthRegeneration = 1;

    /// <summary>
    /// Задержка перед началом регенерации после получения урона.
    /// </summary>
    [SerializeField] private float _regenDelay = 3f;

    /// <summary>
    /// Скорость восстановления здоровья.
    /// </summary>
    /// <returns></returns>
    private float _regenRate = 2f;

    /// <summary>
    /// Отсчёт времени между восстановлением здоровья.
    /// </summary>
    private float _regenTimer = 0f;

    /// <summary>
    /// Таймер задержки регенерации после урона.
    /// </summary>
    private float _regenDelayTimer = 0f;

    /// <summary>
    /// Период неуязвимости после получения урона.
    /// </summary>
    private float _invincibleCooldown = 0.5f;

    /// <summary>
    /// Таймер для отсчёта неуязвимости.
    /// </summary>
    private float _invincibleTimer = 0f;

    /// <summary>
    /// Флаг, показывающий есть ли сейчас неуязвимость к получению урона.
    /// </summary>
    public bool IsInvincible = false;

    /// <summary>
    /// Ссылка на скрипт для управления UI здоровья.
    /// </summary>
    public HealthBar HealthBar;

    public bool IsStarve { get; set; } = false;

    private void Start()
    {
        _currentHealth = _maxHealth;
        HealthBar.SetMaxHealth((int)_maxHealth);
    }

    private void Update()
    {
        CooldownDamage();
        RegenerateHealth();

        // Для отладки
        // Получение 20 ед. урона на пробел
        if (Input.GetKeyDown(KeyCode.Space) && !IsInvincible)
        {
            TakeDamage(20);
        }
        // Восстановление фулл хп на R
        if (Input.GetKeyDown(KeyCode.R))
        {
            _currentHealth = _maxHealth;
            HealthBar.UpdateHealth((int)_currentHealth);
        }
    }

    /// <summary>
    /// Откат неуязвимости.
    /// </summary>
    private void CooldownDamage()
    {
        if (IsInvincible)
        {
            _invincibleTimer -= Time.deltaTime;

            if (_invincibleTimer <= 0)
            {
                IsInvincible = false;
            }
        }
    }

    /// <summary>
    /// Пассивно восстанавливает здорровье.
    /// </summary>
    private void RegenerateHealth()
    {
        if (IsStarve) return;

        // Если здоровье уже максимальное, не восстанавливаем
        if (_currentHealth >= _maxHealth)
        {
            _regenTimer = 0f;
            _regenDelayTimer = 0f;

            return;
        }

        // Если недавно получили урон, ждем задержку
        if (_regenDelayTimer > 0f)
        {
            _regenDelayTimer -= Time.deltaTime;
            return;
        }


        // Обновляем таймер регенерации
        _regenTimer += Time.deltaTime;

        // Если прошло _regenRate секунды, восстанавливаем здоровье
        if (_regenTimer >= _regenRate)
        {
            float healAmount = _healthRegeneration;

            // Не даем здоровью превысить максимум
            if (_currentHealth + healAmount > _maxHealth)
            {
                healAmount = _maxHealth - _currentHealth;
            }

            _currentHealth += healAmount;
            HealthBar.UpdateHealth((int)_currentHealth);

            // Сбрасываем таймер (остаток времени переносим на следующий цикл)
            _regenTimer -= _regenRate;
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
    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        HealthBar.UpdateHealth((int)_currentHealth);

        if (_currentHealth <= 0)
        {
            Die();
        }

        IsInvincible = true;
        _invincibleTimer = _invincibleCooldown;

        // Сбрасываем регенерацию при получении урона
        _regenDelayTimer = _regenDelay;
        _regenTimer = 0f;
    }
    
    /// <summary>
    /// Получение урона.
    /// Реализовать логику расчёта получаемого урона в зависимости от его типа.
    /// </summary>
    /// <param name="damage"></param>
    public void TakeDamage(float damage, DamageType type)
    {
        // Реализовать логику расчёта получаемого урона в зависимости от его типа.

        _currentHealth -= damage;
        HealthBar.UpdateHealth((int)_currentHealth);

        if (_currentHealth <= 0)
        {
            Die();
        }

        IsInvincible = true;
        _invincibleTimer = _invincibleCooldown;

        // Сбрасываем регенерацию при получении урона
        _regenDelayTimer = _regenDelay;
        _regenTimer = 0f;
    }

    /// <summary>
    /// Изменяет значение пассивного восстановления здоровья.
    /// Добавляет к текущему значению восстановления здоровья переданное.
    /// </summary>
    /// <param name="regeration"></param>
    public void ModifyRegerationValue(float regeration)
    {
        _healthRegeneration += regeration;
    }

    /// <summary>
    /// Изменяет скорость пассивного восстановления здоровья.
    /// Добавляет к текущему значению скорости восстановления здоровья переданное.
    /// </summary>
    /// <param name="regeration"></param>
    public void ModifyRegerationRate(float regeration)
    {
        _regenRate += regeration;
    }

    /// <summary>
    /// Восстанавливает здоровье в размере <see cref="healAmount"/>.
    /// </summary>
    /// <param name="healAmount">Объём восстанавливаемого здоровья.</param>
    /// <returns></returns>
    public bool Heal(float healAmount)
    {
        //Если здоровье максимальное - не восстанавливаем
        if(_currentHealth == _maxHealth) return false;
        //В ином случае - восстанавливаем здоровье
        else
        {
            _currentHealth += healAmount;
        }
        //Если перехилили - сбрасываем хп до максимума
        if(_currentHealth > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }
        return true;
    }
}