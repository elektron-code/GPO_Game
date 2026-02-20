using UnityEngine;

/// <summary>
/// Создаёт данные для объекта <see cref="Potion"/>.
/// </summary>
public static class PotionDataGenerator 
{
    /// <summary>
    /// Возвращает ID для объекта <see cref="Potion"/> на основе <see cref="PotionEffect"/>.
    /// </summary>
    /// <param name="effect"></param>
    /// <returns></returns>
    public static string GenerateId(PotionEffect effect)
    {
        // Просто создаем читаемый ID из параметров
        string effectName = effect.GetType().Name.Replace("Effect", "");
        string power = effect.Power.ToString("F1").Replace(",", "_");
        string duration = effect.GetDuration.ToString("F1").Replace(",", "_");

        return $"POTION_{effectName}_{power}_{duration}";
    }

    /// <summary>
    /// Создаёт цвет на основе переданного <see cref="PotionEffect"/>.
    /// </summary>
    /// <param name="effect"></param>
    /// <returns>Сгенерированный объект типа <see cref="Color"/>.</returns>
    public static Color GenerateColor(PotionEffect effect)
    {
        // заглушка. Позже реализовать создание цвета по эффекту.
        return new Color(0, 0, 0);
    }

    /// <summary>
    /// Возвращает описание зелья на основе его эффекта <see cref="PotionEffect"/>.
    /// </summary>
    /// <param name="effect"></param>
    /// <returns></returns>
    public static string GenerateDescription(PotionEffect effect)
    {
        return effect.GetDescription;
    }

    /// <summary>
    /// Возвращает имя зелья на основе его эффекта <see cref="PotionEffect"/>.
    /// </summary>
    /// <param name="effect"></param>
    /// <returns></returns>
    public static string GenerateName(PotionEffect effect)
    {
        return "Зелье " + ChooseName(effect);
    }

    private static string ChooseName(PotionEffect effect)
    {
        return effect.GetType().Name switch
        {
            "HealEffect" => "лечения",
            "RegenerationEffect" => "регенерации",
            "HasteEffect" => "ускорения",
            "DamageEffect" => "урона",
            "DoTEffect" => "периодического урона",
            "PoisonDoTEffect" => "периодического урона ядом",
            "PoisonDamageEffect" => "урона ядом",
            "CompositeEffect" => GenerateCompositeName(effect),
            // Расширять при добавлении новых типов эффектов!!!
            _ => "с неивестным эффектом"
        };
    }

    private static string GenerateCompositeName(PotionEffect effect)
    {
        string result = "";
        if (effect is CompositeEffect composite)
        {
            foreach (var subEffect in composite.GetEffects())
            {
                result += ChooseName(subEffect) + " и ";
            }
            result = result.Remove(result.LastIndexOf(" и "));
        }
        return result;
    }
}
