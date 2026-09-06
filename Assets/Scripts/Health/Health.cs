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

    // ===== События =====
    public event Action<float, float> OnHealthChanged; // current, max
    public event Action OnDeath;
    public event Action<float> OnDamageTaken;
    public event Action<float> OnHealed;

    // ===== Свойства =====
    public float CurrentHealth => _currentHealth;
    public float MaxHealth => _maxHealth;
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
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} initialized with {_currentHealth}/{_maxHealth} HP");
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
        TakeDamage(damage, DamageType.Physical);
    }

    public void TakeDamage(float damage, DamageType type)
    {
        if (_isDead) return;
        if (_isInvincible)
        {
            if (_debugMode)
                Debug.Log($"[Health] {gameObject.name} is invincible, damage blocked");
            return;
        }
        if (damage <= 0) return;

        // ===== ПРИМЕНЕНИЕ СОПРОТИВЛЕНИЙ =====
        // TODO: Применить сопротивления к типу урона
        // float finalDamage = ApplyResistances(damage, type);
        // Пока используем прямой урон
        float finalDamage = damage;

        _currentHealth -= finalDamage;
        _currentHealth = Mathf.Max(_currentHealth, 0f);

        // Уведомления
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        OnDamageTaken?.Invoke(finalDamage);

        if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} took {finalDamage:F1} damage ({type}), HP: {_currentHealth:F1}/{_maxHealth:F1}");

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

    // ===== Public API =====

    /// <summary>
    /// Устанавливает максимальное здоровье.
    /// Текущее здоровье масштабируется пропорционально.
    /// </summary>
    public void SetMaxHealth(float newMaxHealth)
    {
        if (newMaxHealth <= 0)
        {
            Debug.LogWarning($"[Health] Invalid max health value: {newMaxHealth}");
            return;
        }

        float healthPercent = _currentHealth / _maxHealth;
        _maxHealth = newMaxHealth;
        _currentHealth = Mathf.Min(_maxHealth * healthPercent, _maxHealth);

        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} max HP changed to {_maxHealth:F1}, current: {_currentHealth:F1}");
    }

    /// <summary>
    /// Восстанавливает здоровье до максимума.
    /// </summary>
    public void RestoreFullHealth()
    {
        if (_isDead) return;

        _currentHealth = _maxHealth;
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} fully healed");
    }

    /// <summary>
    /// Сбрасывает состояние здоровья (для респавна).
    /// </summary>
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

    /// <summary>
    /// Включает/отключает регенерацию.
    /// </summary>
    public void SetRegenerationEnabled(bool enabled)
    {
        _isRegenerationEnabled = enabled;
        if (!enabled)
        {
            _regenerationTimer = 0f;
            _regenerationDelayTimer = 0f;
        }

        if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} regeneration set to {enabled}");
    }

    /// <summary>
    /// Делает существо неуязвимым на время.
    /// </summary>
    public void MakeInvincible(float duration)
    {
        _isInvincible = true;
        _invincibilityTimer = Mathf.Max(_invincibilityTimer, duration);

        if (_debugMode)
            Debug.Log($"[Health] {gameObject.name} invincible for {duration:F1}s");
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

    // ===== ЗАГОТОВКА ДЛЯ СОПРОТИВЛЕНИЙ =====

    /// <summary>
    /// Применяет сопротивления к урону.
    /// Будет расширена при добавлении системы сопротивлений.
    /// </summary>
    private float ApplyResistances(float damage, DamageType type)
    {
        // TODO: Реализовать систему сопротивлений
        // Вариант 1: Получить компонент Сопротивлений
        // var resistance = GetComponent<Сопротивления>();


        return damage;
    }

    // ===== Editor =====

#if UNITY_EDITOR
    [ContextMenu("Debug/Heal Full")]
    private void DebugHealFull()
    {
        RestoreFullHealth();
    }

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
        ResetHealth();
    }
#endif
}