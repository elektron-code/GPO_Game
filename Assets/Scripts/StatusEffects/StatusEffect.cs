using System.Collections;
using UnityEngine;

/// <summary>
/// Описывает эффекты зелий.
/// </summary>
public abstract class StatusEffect
{
    private protected string _name;
    private protected string _description;
    private protected float _effectPower;
    private protected float _basePower;
    private protected float _duration;
    private protected StatusEffectLevel _level;

    public string GetName => _name;
    public string GetDescription => _description;

    /// <summary>
    /// Сила эффекта (объём восстановления, кол-во урона и пр.).
    /// </summary>
    public float Power
    {
        get { return _effectPower; }
        set { _effectPower = value; }
    }
    
    /// <summary>
    /// Сила ингредиентов для определения уровня эффекта.
    /// </summary>
    public float BasePower
    {
        get { return _basePower; }
        set { _basePower = value; }
    }
    public float GetDuration => _duration;
    public StatusEffectLevel GetLevel => _level;

    public StatusEffect(float duration, float effectPower, float basePower,  StatusEffectLevel level)
    {
        _duration = duration;
        _effectPower = effectPower;
        _basePower = basePower;
        _level = level;
    }

    /// <summary>
    /// Use для применения мгновенных эффектов.
    /// </summary>
    /// <param name="target"> Цель, на которую будет действовать эффект.</param>
    public abstract void Use(GameObject target);

    /// <summary>
    /// Для эффектов с течением времени.
    /// По умолчанию — ничего не делает.
    /// </summary>
    public virtual IEnumerator EffectRoutine(GameObject target)
    {
        yield break;
    }

    public virtual void Cancel(GameObject target)
    {
        // По умолчанию ничего не делает
    }
}