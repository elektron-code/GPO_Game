using System.Collections.Generic;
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
        // Обработка составного эффекта
        if (effect is CompositeEffect composite)
        {
            // Собираем ID из дочерних эффектов
            List<string> childIds = new List<string>();

            foreach (var subEffect in composite.GetEffects())
            {
                // Рекурсивно генерируем ID для каждого дочернего эффекта
                string childId = GenerateId(subEffect);

                // Убираем префикс "POTION_" у дочерних 
                if (childId.StartsWith("POTION_"))
                    childId = childId.Substring(7);

                childIds.Add(childId);
            }

            // Сортируем для детерминированности (если порядок не важен)
            //childIds.Sort();

            return $"POTION_COMPOSITE_{string.Join("_", childIds)}";
        }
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
        // Получаем тип эффекта
        string effectType = effect.GetType().Name;

        // Добавьте отладочный вывод
        Color result = effectType switch
        {
            "HealEffect" => new Color(1f, 0.2f, 0.2f),
            "RegenerationEffect" => new Color(1f, 0.5f, 0.5f),
            "HasteEffect" => new Color(0.2f, 0.8f, 0.2f),
            "DamageEffect" => new Color(0.6f, 0.2f, 0.2f),
            "PoisonDamageEffect" => new Color(0.3f, 0.8f, 0.3f),
            "DoTEffect" => new Color(1f, 0.5f, 0f),
            "PoisonDoTEffect" => new Color(0.3f, 0.6f, 1f),
            //"LightningEffect" => new Color(1f, 1f, 0.2f),
            "CompositeEffect" => GenerateCompositeColor(effect as CompositeEffect),
            _ => new Color(1f, 1f, 1f),// GenerateRandomColorFromPower(effect)
        };

        // Для отладки
        Debug.Log($"Generated color for {effectType}: R={result.r}, G={result.g}, B={result.b}");

        return result;
    }

    private static Color GenerateCompositeColor(CompositeEffect composite)
    {
        if (composite == null || composite.GetEffects().Count == 0)
            return Color.white;

        // Смешиваем цвета всех вложенных эффектов
        Color result = Color.black;
        int count = 0;

        foreach (var subEffect in composite.GetEffects())
        {
            result += GenerateColor(subEffect);
            count++;
        }

        // Усредняем
        return new Color(
            result.r / count,
            result.g / count,
            result.b / count
        );
    }

    private static Color GenerateRandomColorFromPower(PotionEffect effect)
    {
        // Используем силу эффекта для вариаций
        float power = Mathf.Clamp01(effect.Power / 100f);

        // Генерируем цвет на основе хэша от имени + сила
        int hash = effect.GetName.GetHashCode() + (int)(power * 100);
        System.Random random = new System.Random(hash);

        return new Color(
            (float)random.NextDouble(),
            (float)random.NextDouble(),
            (float)random.NextDouble()
        );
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
