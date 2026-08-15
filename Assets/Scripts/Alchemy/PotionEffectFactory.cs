using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Создаёт объекты конкретных типов <see cref="PotionEffect"/>.
/// </summary>
public static class PotionEffectFactory 
{
    /// <summary>
    /// Создаёт необходимый тип <see cref="PotionEffect"/> по имени класса.
    /// </summary>
    /// <param name="className">Имя создаваемого класса.</param>
    /// <param name="power">Параметр силы эффекта.</param>
    /// <param name="duration">Параметр длительности эффекта.</param>
    /// <returns><see cref="PotionEffect"/> нужного типа.</returns>
    public static PotionEffect CreateEffect(string className, float duration, float power, float basePower, PotionLevel level)
    {
        return className.ToLower() switch
        {
            "healeffect" => new HealEffect(duration, power, basePower, level),
            "regenerationeffect" => new RegenerationEffect(duration, power, basePower, level),
            "hasteeffect" => new HasteEffect(duration, power, basePower, level),
            "damageeffect" => new DamageEffect(duration, power, basePower, level),
            "doteffect" => new DoTEffect(duration, power, basePower, level),
            "poisondoteffect" => new PoisonDoTEffect(duration, power, basePower, level),
            "poisondamageeffect" => new PoisonDamageEffect(duration, power, basePower, level),
            "compositeeffect" => new CompositeEffect(duration, power, basePower, level, new List<PotionEffect>()),
            _ => null
            //Для расширения фабрики таким же образом преобразуем строки в типы
        };
    }

    /// <summary>
    /// Создаёт объект типа <see cref="CompositeEffect"/>
    /// </summary>
    /// <param name="duration"></param>
    /// <param name="power"></param>
    /// <param name="effects"></param>
    /// <returns></returns>
    public static CompositeEffect CreateCompositeEffect(float duration, float power, float basePower, PotionLevel level, List<PotionEffect> effects)
    {
        // Вся ответственность за сборку ложится сюда
        return new CompositeEffect(duration, power, basePower, level, effects);
    }
}
