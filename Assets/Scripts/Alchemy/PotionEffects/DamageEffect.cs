using UnityEngine;

public class DamageEffect : PotionEffect
{
    public DamageEffect(float duration, float power, PotionLevel level)
        : base(duration, power, level)
    {
        _name = "Урон";

        _description = $"Наносит {power} урона";
    }

    public override void Use(GameObject target)
    {
        target.GetComponent<Health>().TakeDamage(_power);
    }
}