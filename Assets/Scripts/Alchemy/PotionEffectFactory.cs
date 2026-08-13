using System.Collections.Generic;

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
    public static PotionEffect CreateEffect(string className, float power)
    {
        return className.ToLower() switch
        {
            "healeffect" => new HealEffect(power),
            "regenerationeffect" => new RegenerationEffect(power),
            "hasteeffect" => new HasteEffect(power),
            "damageeffect" => new DamageEffect(power),
            "doteffect" => new DoTEffect(power),
            "poisondoteffect" => new PoisonDoTEffect(power),
            "poisondamageeffect" => new PoisonDamageEffect(power),
            "compositeeffect" => new CompositeEffect(power, new List<PotionEffect>()),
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
    public static CompositeEffect CreateCompositeEffect(float duration, float power, List<PotionEffect> effects)
    {
        // Вся ответственность за сборку ложится сюда
        return new CompositeEffect(power, effects);
    }

    /// <summary>
    /// Создаёт объект типа <see cref="HealEffect"/>.
    /// На тот случай если будет нужна более сложная логика создания.
    /// </summary>
    /// <param name="power">Параметр силы эффекта.</param>
    /// <param name="duration">Параметр длительности эффекта.</param>
    /// <returns>Объект типа <see cref="HealEffect"/>.</returns>
    private static PotionEffect CreateHealEffect(float power, float duration)
    {
        return new HealEffect(power);
    }
}
