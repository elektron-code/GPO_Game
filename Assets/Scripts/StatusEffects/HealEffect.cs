using UnityEngine;

public class HealEffect : StatusEffect
{
    public HealEffect(float duration, float power, float basePower, StatusEffectLevel level)
        : base(duration, power, basePower, level)
    {
        _name = "Исцеление";
        _description = $"Восстанавливает {power} здоровья";
    }

    /// <summary>
    /// Восстанавливает здоровье цели.
    /// </summary>
    /// <param name="target"></param>
    public override void Use(GameObject target)
    {
        target.GetComponent<IDamageable>().Heal(_effectPower);
    }
}