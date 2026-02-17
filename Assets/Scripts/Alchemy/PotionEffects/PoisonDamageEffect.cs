using UnityEngine;

public class PoisonDamageEffect : PotionEffect
{
    public PoisonDamageEffect(float duration, float power)
        : base(duration, power)
    {
        _name = "Урон ядом";

        _description = $"Наносит {power} урона ядом";
    }

    public override void Use(GameObject target)
    {
        target.GetComponent<Health>().TakeDamage(_power, DamageType.Poison);
    }
}
