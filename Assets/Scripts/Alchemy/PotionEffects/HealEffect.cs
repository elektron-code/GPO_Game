using UnityEngine;

/// <summary>
/// 
/// </summary>
public class HealEffect : PotionEffect
{
    public HealEffect(float duration, float power) 
        : base(duration, power)
    {
        _name = "Исцеление";
        _description = "Восстанавливает здоровье";
    }

    public override void Use(GameObject target)
    {
        //Здесь будет описана логика применения данного эффекта.
    }
}
