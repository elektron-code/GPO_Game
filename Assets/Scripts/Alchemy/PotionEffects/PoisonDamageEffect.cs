using UnityEngine;

public class PoisonDamageEffect : PotionEffect
{
    public PoisonDamageEffect(float duration, float power, PotionLevel level)
        : base(duration, power, level)
    {
        _name = "Урон ядом";

        _description = $"Наносит {power} урона ядом";
    }

    public override void Use(GameObject target)
    {
        target.GetComponent<Health>().TakeDamage(_power, DamageType.Poison);
    }
}