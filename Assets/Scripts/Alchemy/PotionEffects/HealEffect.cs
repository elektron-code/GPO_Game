using UnityEngine;

/// <summary>
/// 
/// </summary>
public class HealEffect : PotionEffect
{
    public HealEffect(string name, string description, float duration, float power) 
        : base(name, description, duration, power)
    {
        
    }

    public override void Use(GameObject target)
    {
        //Здесь будет описана логика применения данного эффекта.
    }
}
