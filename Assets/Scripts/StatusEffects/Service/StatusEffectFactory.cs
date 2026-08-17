using System.Collections.Generic;

/// <summary>
/// Создаёт объекты конкретных типов <see cref="StatusEffect"/>.
/// </summary>
public class StatusEffectFactory : IStatusEffectFactory
{

    private readonly EffectParams _effectParams;
    private readonly StatusEffectLevelConfig _levelConfig;

    public StatusEffectFactory(EffectParams effectParams, StatusEffectLevelConfig levelConfig)
    {
        _effectParams = effectParams;
        _levelConfig = levelConfig;
    }
    /// <summary>
    /// Создаёт необходимый тип <see cref="StatusEffect"/> по имени класса.
    /// </summary>
    /// <param name="className"></param>
    /// <param name="basePower"></param>
    /// <returns></returns>
    public StatusEffect CreateEffect(string className, float basePower)
    {
        StatusEffectLevel level = _levelConfig.GetLevel(basePower);

        EffectParameter param = _effectParams.GetParams(className, level);
        if (param == null) return null;

        // Создаём эффект
        return CreateEffectInternal(className, param.Duration, param.Power, basePower, level);
    }

    /// <summary>
    /// Создаёт объект типа <see cref="CompositeEffect"/>
    /// </summary>
    /// <param name="duration"></param>
    /// <param name="power"></param>
    /// <param name="effects"></param>
    /// <returns></returns>
    public CompositeEffect CreateCompositeEffect(float duration, float power, float basePower, StatusEffectLevel level, List<StatusEffect> effects)
    {
        // Вся ответственность за сборку ложится сюда
        return new CompositeEffect(duration, power, basePower, level, effects);
    }

    /// <summary>
    /// Создаёт необходимый тип <see cref="StatusEffect"/> по имени класса.
    /// </summary>
    /// <param name="className">Имя создаваемого класса.</param>
    /// <param name="power">Параметр силы эффекта.</param>
    /// <param name="duration">Параметр длительности эффекта.</param>
    /// <returns><see cref="StatusEffect"/> нужного типа.</returns>
    private StatusEffect CreateEffectInternal(string className, float duration, float power, float basePower, StatusEffectLevel level)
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
            "compositeeffect" => new CompositeEffect(duration, power, basePower, level, new List<StatusEffect>()),
            _ => null
            //Для расширения фабрики таким же образом преобразуем строки в типы
        };
    }
}
