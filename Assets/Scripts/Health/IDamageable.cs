public interface IDamageable
{
    void TakeDamage(float damage);
    void TakeDamage(float damage, DamageType type);


    event System.Action<float> OnDamageTaken;
}