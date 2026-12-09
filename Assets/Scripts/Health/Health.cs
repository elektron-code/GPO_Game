using UnityEngine;
using VContainer;
using System;

/// <summary>
/// Универсальная система здоровья для любых существ.
/// Реализует IHealthData, IDamageable, IHealable.
/// </summary>
public class Health : MonoBehaviour, IHealthData, IDamageable, IHealable
{
    [Header("Health Settings")]
    [SerializeField] private float _maxHealth = 100;
    [SerializeField] private float _currentHealth;

    [Header("Regeneration Settings")]
    [SerializeField] private bool _enableRegeneration = false;
    [SerializeField] private float _regenerationAmount = 1f;
    [SerializeField] private float _regenerationRate = 2f; // Раз в N секунд
    [SerializeField] private float _regenerationDelay = 3f; // Задержка перед началом регенерации после получения урона

    [Header("Invincibility")]
    [SerializeField] private float _invincibilityCooldown = 0.2f;

    [Header("Debug")]
    [SerializeField] private bool _debugMode = false;

    // ===== Состояние =====
    private bool _isDead = false;
    private bool _isInvincible = false;
    private float _invincibilityTimer = 0f;

    // ===== Регенерация =====
    private float _regenerationTimer = 0f;
    private float _regenerationDelayTimer = 0f;
    private bool _isRegenerationEnabled = false;

    // ===== Сопротивления к типам урона =====
    private IDamageResistant _damageResistance;

    // ===== События =====
    public event Action<float, float> OnHealthChanged; // current, max
    public event Action OnDeath;
    public event Action<float> OnDamageTaken;
    public event Action<float> OnHealed;

    // ===== Свойства =====
    public float CurrentHealth => _currentHealth;
    public float MaxHealth
    {
        get { return _maxHealth; }
        set 
        {
            if (value <= 0)
            {
                return;
            }
            _maxHealth = value;
        }
    }
    public bool IsDead => _isDead;
    public bool IsRegenerationEnabled 
    { 
        get => _enableRegeneration; 
        set => _enableRegeneration = value;  
    }
    public bool IsFullHealth => _currentHealth >= _maxHealth;

    // ===== Unity Lifecycle =====

    private void Awake()
    {
        _currentHealth = _maxHealth;
        _isRegenerationEnabled = _enableRegeneration;
        _damageResistance = GetComponent<IDamageResistant>();
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        /*if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} initialized with {_currentHealth}/{_maxHealth} HP");*/
    }

    private void Update()
    {
        if (_isDead) return;

        UpdateInvincibility();
        UpdateRegeneration();
    }

    // ===== Обновление состояний =====

    private void UpdateInvincibility()
    {
        if (_isInvincible)
        {
            _invincibilityTimer -= Time.deltaTime;
            if (_invincibilityTimer <= 0f)
            {
                _isInvincible = false;

                if (_debugMode)
                    Debug.Log($"[Health] {gameObject.name} is no longer invincible");
            }
        }
    }

    private void UpdateRegeneration()
    {
        if (!_isRegenerationEnabled || _isDead || IsFullHealth) return;

        // Задержка после получения урона
        if (_regenerationDelayTimer > 0f)
        {
            _regenerationDelayTimer -= Time.deltaTime;
            return;
        }

        _regenerationTimer += Time.deltaTime;
        if (_regenerationTimer >= _regenerationRate)
        {
            _regenerationTimer = 0f;
            Heal(_regenerationAmount);
        }
    }

    // ===== IDamageable =====

    public void TakeDamage(float damage)
    {
        if (_isDead) return;
        if (_isInvincible)
        {
            if (_debugMode)
                Debug.Log($"[Health] {gameObject.name} is invincible, damage blocked");
            return;
        }
        if (damage <= 0) return;

        _currentHealth -= damage;
        _currentHealth = Mathf.Max(_currentHealth, 0f);

        // Уведомления
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        OnDamageTaken?.Invoke(damage);

        if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} took {damage:F1} damage, HP: {_currentHealth:F1}/{_maxHealth:F1}");

        // Активация неуязвимости
        if (_invincibilityCooldown > 0f)
        {
            _isInvincible = true;
            _invincibilityTimer = _invincibilityCooldown;
        }

        // Сброс регенерации
        if (_isRegenerationEnabled)
        {
            _regenerationDelayTimer = _regenerationDelay;
            _regenerationTimer = 0f;
        }

        // Проверка смерти
        if (_currentHealth <= 0f)
        {
            Die();
        }
    }

    public void TakeDamage(float damage, DamageType type)
    {
        float finalDamage = ApplyResistances(damage, type);
        TakeDamage(finalDamage);
    }

    // ===== IHealable =====

    public void Heal(float amount)
    {
        if (_isDead) return;
        if (amount <= 0) return;
        if (IsFullHealth)
        {
            if (_debugMode)
                Debug.Log($"[Health] {gameObject.name} is already at full health");
            return;
        }

        float previousHealth = _currentHealth;
        _currentHealth = Mathf.Min(_currentHealth + amount, _maxHealth);
        float actualHeal = _currentHealth - previousHealth;

        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        OnHealed?.Invoke(actualHeal);

        if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} healed {actualHeal:F1} HP, now {_currentHealth:F1}/{_maxHealth:F1}");
    }

    // ===== IHealthData =====
    public void ResetHealth()
    {
        _isDead = false;
        _currentHealth = _maxHealth;
        _isInvincible = false;
        _invincibilityTimer = 0f;
        _regenerationTimer = 0f;
        _regenerationDelayTimer = 0f;

        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} health reset to {_currentHealth:F1}/{_maxHealth:F1}");
    }

    public void SetHealth(float currentHealth, float maxHealth)
    {
        _maxHealth = maxHealth;
        _currentHealth = currentHealth;
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

    }

    // ===== Private Methods =====

    private void Die()
    {
        if (_isDead) return;

        _isDead = true;
        OnDeath?.Invoke();

        if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} died");
    }

    /// <summary>
    /// Применяет сопротивления к получаемому урону.
    /// </summary>
    private float ApplyResistances(float damage, DamageType type)
    {
        // Если нет компонента сопротивлений — возвращаем полный урон
        if (_damageResistance == null)
            return damage;

        // Проверяем иммунитет
        if (_damageResistance.IsImmune(type))
        {
            if (_debugMode)
                Debug.Log($"[Health] {gameObject.name} is immune to {type} damage!");
            return 0f;
        }

        // Получаем сопротивление
        float resistance = _damageResistance.GetResistance(type);

        // Применяем сопротивление (уменьшаем урон)
        // resistance = 0 → урон без изменений
        // resistance = 0.5 → урон уменьшен на 50%
        // resistance = -0.5 → урон увеличен на 50%
        float finalDamage = damage * (1f - resistance);

        // Защита от отрицательного урона (если сопротивление > 1, что невозможно)
        finalDamage = Mathf.Max(finalDamage, 0f);

        if (_debugMode && Mathf.Abs(finalDamage - damage) > 0.01f)
        {
            Debug.Log($"[Health] Resistance applied: {resistance:P0} → {damage:F1} → {finalDamage:F1}");
        }

        return finalDamage;
    }


#if UNITY_EDITOR

    [ContextMenu("Debug/Take 10 Damage")]
    private void DebugTakeDamage()
    {
        TakeDamage(10f, DamageType.Physical);
    }

    [ContextMenu("Debug/Take 10 Fire Damage")]
    private void DebugTakeFireDamage()
    {
        TakeDamage(10f, DamageType.Fire);
    }

    [ContextMenu("Debug/Reset Health")]
    private void DebugReset()
    {
        _isDead = false;
        _currentHealth = _maxHealth;
        _isInvincible = false;
        _invincibilityTimer = 0f;
        _regenerationTimer = 0f;
        _regenerationDelayTimer = 0f;

        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} health reset to {_currentHealth:F1}/{_maxHealth:F1}");
    }

    [ContextMenu("Debug/Die")]
    private void DebugDie()
    {
        TakeDamage(500);
    }

#endif
}