using UnityEngine;

public class PoisonDamageEffect : StatusEffect
{
    public PoisonDamageEffect(float duration, float power, float basePower, StatusEffectLevel level)
        : base(duration, power, basePower, level)
    {
        _name = "Урон ядом";

        _description = $"Наносит {power} урона ядом";
    }

    public override void Use(GameObject target)
    {
        target.GetComponent<IDamageable>().TakeDamage(_effectPower, DamageType.Poison);
    }
}