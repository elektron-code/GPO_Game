using System.Collections.Generic;
using UnityEngine;

public class CompositeEffect : PotionEffect
{
    private readonly List<PotionEffect> _effects;

    public CompositeEffect(float duration, float power, float basePower, PotionLevel level, List<PotionEffect> effects)
        : base(duration, power, basePower, level)
    {
        _name = "Составной эффект";
        _effects = effects;
        _description = GetDescriptions(effects);

        _level = PotionLevel.Perfect;
        foreach (var effect in effects)
        {
            if (effect.GetLevel < _level)
            {
                _level = effect.GetLevel;
            }
        }
    }

    public override void Use(GameObject target)
    {
        // Логика применения композитного эффекта (например, вызов Use на каждом вложенном эффекте)
        foreach (var effect in _effects)
        {
            effect.Use(target);
        }
    }

    /// <summary>
    /// Точка доступа к списку <see cref="PotionEffect"/> внути объекта.
    /// Для сериализации.
    /// </summary>
    /// <returns></returns>
    public IReadOnlyList<PotionEffect> GetEffects()
    {
        return _effects.AsReadOnly();
    }

    private string GetDescriptions(List<PotionEffect> effects)
    {
        if (effects.Count == 0 || effects == null)
        {
            return "";
        }
        string result = "";
        foreach (var effect in effects)
        {
            if (effect != null)
            {
                result += effect.GetDescription + " и ";
            }
        }
        return result = result.Remove(result.LastIndexOf(" и "));
    }
}
