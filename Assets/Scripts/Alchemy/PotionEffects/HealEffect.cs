using UnityEngine;

/// <summary>
/// 
/// </summary>
public class HealEffect : PotionEffect
{
    public HealEffect(float duration, float power, float basePower, PotionLevel level)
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
        target.GetComponent<Health>().Heal(_effectPower);
    }
}