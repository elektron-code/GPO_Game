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
    private protected PotionLevel _level;

    public string GetName => _name;
    public string GetDescription => _description;
    public float Power
    {
        get { return _power; }
        set { _power = value; }
    }
    public float GetDuration => _duration;
    public PotionLevel GetLevel => _level;

    public PotionEffect(float duration, float power, PotionLevel level)
    {
        _duration = duration;
        _power = power;
        _level = level;
    }

    public abstract void Use(GameObject target);
}