using UnityEngine;

public class DamageEffect : PotionEffect
{
    public DamageEffect(float power)
        : base(power)
    {
        _name = "Урон";

        _description = $"Наносит {power} урона";
    }

    public override void Use(GameObject target)
    {
        target.GetComponent<Health>().TakeDamage(_power);
    }
}
