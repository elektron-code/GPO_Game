using System.Collections.Generic;
using UnityEngine;

public class CompositeEffect : PotionEffect
{
    private readonly List<PotionEffect> _effects;

    public CompositeEffect(float duration, float power, List<PotionEffect> effects)
        : base(duration, power)
    {
        // Позже поменять логику определения названия и описания
        _name = "Составное зелье";
        _description = "Зелье с несколькими эффектами";
        _effects = effects;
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
}
