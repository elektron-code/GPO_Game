using UnityEngine;

/// <summary>
/// Эффект лечения.
/// </summary>
public class HealEffect : PotionEffect
{
    public HealEffect(float power) 
        : base(power)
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
        target.GetComponent<Health>().Heal(_power);
    }
}
