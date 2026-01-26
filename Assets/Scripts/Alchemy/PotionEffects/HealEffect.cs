using UnityEngine;

/// <summary>
/// 
/// </summary>
public class HealEffect : PotionEffect
{
    public HealEffect(string name, string description, int duration) 
        : base(name, description, duration)
    {
        
    }

    public override void Use(GameObject target)
    {
        //Здесь будет описана логика применения данного эффекта.
    }
}
