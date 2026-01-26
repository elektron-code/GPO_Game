using UnityEngine;

/// <summary>
/// Описывает эффекты зелий.
/// </summary>
public abstract class PotionEffect
{
    private protected string _name;
    private protected string _description;
    private protected float _power;
    public string GetName => _name;
    public string GetDescription => _description;
    public float GetDuration => _power;

    public PotionEffect(string name, string description, int duration)
    {
        _name = name;
        _description = description;
        _power = duration;
    }

    public abstract void Use(GameObject target);
}
