using UnityEngine;

public class DamageEffect : PotionEffect
{
    public DamageEffect(float duration, float power, float basePower, PotionLevel level)
        : base(duration, power, basePower, level)
    {
        _name = "Урон";

        _description = $"Наносит {power} урона";
    }

    public override void Use(GameObject target)
    {
        target.GetComponent<IDamageable>().TakeDamage(_effectPower);
    }
}