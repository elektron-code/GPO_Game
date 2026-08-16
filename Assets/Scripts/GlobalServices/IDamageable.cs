public interface IDamageable
{
    float CurrentHealth { get; }
    float MaxHealth { get; }
    bool IsDead { get; }
    void Heal(float amount);
    void TakeDamage(float damage);
    void TakeDamage(float damage, DamageType type);
}