using UnityEngine;

/// <summary>
/// Описывает эффекты зелий.
/// </summary>
public abstract class PotionEffect
{
    private protected string _name;
    private protected string _description;
    private protected float _power;
    private protected float _duration;


    public string GetName => _name;
    public string GetDescription => _description;
    public float GetDuration => _duration;
    public float GetPower => _power;

    public PotionEffect(string name, string description, float duration, float power)
    {
        _name = name;
        _description = description;
        _duration = duration;
        _power = power;
    }

    public abstract void Use(GameObject target);
}
