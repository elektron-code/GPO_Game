/// <summary>
/// Интерфейс для чтения данных о здоровье.
/// Используется для UI, отображения состояния.
/// </summary>
public interface IHealthData
{
    float CurrentHealth { get; }
    float MaxHealth { get; set; }
    bool IsDead { get; }

    event System.Action<float, float> OnHealthChanged; // current, max
    event System.Action OnDeath;

    /// <summary>
    /// Восстанавливает здоровье игрока до максимума.
    /// </summary>
    void ResetHealth();

    void SetHealth(float currentHealth, float maxHealth);
}