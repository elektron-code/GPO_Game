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
    public static PotionEffect CreateEffect(string className, float power, float duration)
    {
        return className.ToLower() switch
        {
            "healeffect" => new HealEffect(power, duration),
            _ => null
            //Для расширения фабрики таким же образом преобразуем строки в типы
        };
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
        return new HealEffect(power, duration);
    }
}
