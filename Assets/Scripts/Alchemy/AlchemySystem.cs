using UnityEngine;
using System.Collections.Generic;
using NUnit.Framework.Internal;

/// <summary>
/// Реализует логику создания объекта <see cref="Potion"/>.
/// </summary>
public class AlchemySystem
{
    private readonly AlchemyRules _rules;
    private readonly string _pathToPotionIcon = "Sprites/Icons/Items/Potions/Bottle"; 

    public AlchemySystem(AlchemyRules rules)
    {
        _rules = rules;
    }

    /// <summary>
    /// Создаёт объект <see cref="Potion"/> на основе переденного <see cref="PotionEffect"/>.
    /// Если такой <see cref="Potion"/> уже был когла-либо создан, то создавать не будет.
    /// </summary>
    /// <param name="resultEffect"></param>
    /// <returns>Id необходимого <see cref="Potion"/>.</returns>
    public string CreatePotion(PotionEffect resultEffect)
    {
        if (resultEffect == null) return null;

        // Вычисляем параметры для создаваемого Potion
        string id = PotionDataGenerator.GenerateId(resultEffect);
        string name = PotionDataGenerator.GenerateName(resultEffect);
        string description = PotionDataGenerator.GenerateDescription(resultEffect);
        Color color = PotionDataGenerator.GenerateColor(resultEffect);
        
        // Проверяем, создавалось ли уже зелье с таким эффектом
        Item item = ItemController.Instance.GetItem(id);
        if (item != null)
        {
            return id;
        }

        // Если нет - то создаём это зелье
        Potion resultPotion = new Potion
            (id, name, description, _pathToPotionIcon, true, resultEffect, color);

        //Сохраняем в базу предметов и в JSON файл
        ItemController.Instance.AddNewPotion(resultPotion);

        return id;
    }

    /// <summary>
    /// Создаёт объект <see cref="PotionEffect"/> из переданного ингредиента.
    /// </summary>
    /// <param name="firstIngredient"></param>
    /// <param name="secondIngredient"></param>
    /// <returns>Созданный <see cref="PotionEffect"/>.</returns>
    public PotionEffect BrewPotion(Ingredient ingredient)
    {
        // Ищем правило для одиночного атрибута
        BaseEffectDefinition rule = _rules.BaseEffects.Find(
            r => r.Attribute == ingredient.Attribute
        );

        if (rule == null)
        {
            return null;
        }

        // Объявляем переменные для создания эффекта
        // duration = 0 для эффектов не имеющих длительности
        float power = ingredient.Power;
        float duration = 0f;

        // Собираем эффект 
        PotionEffect resultEffect = PotionEffectFactory.CreateEffect
            (rule.ResultEffectClassName, power, duration);

        return resultEffect;
    }

    /// <summary>
    /// Создаёт объект <see cref="PotionEffect"/> из переданных ингредиентов.
    /// </summary>
    /// <param name="firstIngredient"></param>
    /// <param name="secondIngredient"></param>
    /// <returns>Созданный <see cref="PotionEffect"/>.</returns>
    public PotionEffect BrewPotion(Ingredient firstIngredient, Ingredient secondIngredient)
    {
        // Ищем правило для комбинации атрибутов
        PrimaryInteraction rule = _rules.PrimaryInteractions.Find(
            r => r.Attribute1 == firstIngredient.Attribute &&
            r.Attribute2 == secondIngredient.Attribute
        );

        // Если правила нет - возвращает null
        if (rule == null)
        {
            return null;
        }

        // Объявляем переменные для создания эффекта
        // duration = 0 для эффектов не имеющих длительности
        float power;
        float duration = 0f;

        // Вычисляем значения параметров эффекта
        power = FormulaCalculator.CalculateValue
            (rule.PowerFormula, firstIngredient.Power, secondIngredient.Power);
        if (rule.IsCalculateDuration)
        {
            duration = FormulaCalculator.CalculateValue
                (rule.DurationFormula, firstIngredient.Power, secondIngredient.Power);
        }

        // Собираем эффект 
        PotionEffect resultEffect = PotionEffectFactory.CreateEffect
            (rule.ResultEffectClassName, power, duration);

        return resultEffect;
    }

    /// <summary>
    /// Создаёт объект <see cref="PotionEffect"/> модифицируя уже готовый эффект переданным ингредиентом.
    /// </summary>
    /// <param name="firstIngredient"></param>
    /// <param name="secondIngredient"></param>
    /// <returns>Созданный <see cref="PotionEffect"/>.</returns>
    public PotionEffect BrewPotion(PotionEffect effect, Ingredient ingredient)
    { 
        if (effect == null) { return null; }
        // Если переданный эффект составной (состоит из 2 подэффектов)
        if (effect is CompositeEffect composite)
        {
            return ModifyCompositeEffect(ingredient, composite);
        }

        // Ищем правило для модификации эффекта
        ModificationRule rule = _rules.ModificationRules.Find(
            r => r.ModifiedEffectClassName == effect.GetType().Name &&
            r.ModifierAttribute == ingredient.Attribute
        );

        if (rule == null)
        {
            return null;
        }

        // Объявляем переменные для создания эффекта
        // duration = 0 для эффектов не имеющих длительности
        float power;
        float duration = 0f;

        // Вычисляем значения параметров эффекта
        power = FormulaCalculator.CalculateValue
            (rule.PowerFormula, effect.Power, ingredient.Power);
        if (rule.IsCalculateDuration)
        {
            duration = FormulaCalculator.CalculateValue
                (rule.DurationFormula, effect.GetDuration, ingredient.Power);
        }
        if (duration < 0 || power < 0)
        {
            return null;
        }
        // Собираем эффект 
        PotionEffect resultEffect = PotionEffectFactory.CreateEffect
            (rule.ResultEffectClassName, power, duration);

        return resultEffect;
    }

    /// <summary>
    /// Создаёт объект <see cref="CompositeEffect"/> из двух эффектов.
    /// </summary>
    /// <param name="effect1"></param>
    /// <param name="effect2"></param>
    /// <returns></returns>
    public PotionEffect BrewPotion(PotionEffect effect1, PotionEffect effect2)
    {
        if (effect1 == null) { return null; }
        if (effect2 == null) { return null; }
        List<PotionEffect> effects = new List<PotionEffect> { effect1, effect2 };

        // Ищем правило для создания эффекта
        CompositionRule rule = _rules.CompositeRules.Find(
            r => r.FirstEffect == effect1.GetType().Name &&
            r.SecondEffect == effect2.GetType().Name
        );

        if (rule == null)
        {
            return null;
        }

        return PotionEffectFactory.CreateCompositeEffect(0, 0, effects);
    }

    /// <summary>
    /// Проводит преобразования над <see cref="CompositeEffect"/>.
    /// </summary>
    /// <param name="ingredient"></param>
    /// <param name="composite"></param>
    /// <returns> Новый <see cref="CompositeEffect"/> если на выходе получили 2 эффекта.
    /// Новый <see cref="PotionEffect"/> если на выходе получили 1 эффект.
    /// null если на выходе нету эффектов.</returns>
    private PotionEffect ModifyCompositeEffect(Ingredient ingredient, CompositeEffect composite)
    {
        // Список из которого будем собирать новый эффект
        List<PotionEffect> effects = new List<PotionEffect>();

        // Список по которому смотрим, сколько всего эффектов у нас получилось
        // Используется в том случае, если один эффект преобразовался в составной, 
        // а другой был уничтожен
        List<PotionEffect> totalEffects = new List<PotionEffect>();

        // Проходимся по каждому эффекту
        foreach (var compositePart in composite.GetEffects())
        {
            // Преобразовываем
            PotionEffect newEffect = BrewPotion(compositePart, ingredient);

            // Если нет правила для создания нового эффекта
            // То есть взаимодействие данных частей невозможно
            if (newEffect == null) continue;

            // Защита от рекурсивного CompositeEffect
            // Если в результате преобразования мы получили новый составной эффект
            // То сохраняем только искодный эффект и ослабляем его
            if (newEffect is CompositeEffect subComposite)
            {
                foreach (var compositePart2 in subComposite.GetEffects())
                {
                    totalEffects.Add(compositePart2);
                }
                // Возможно, стоит пересмотреть логику ослабления и сделать её на основе параметров ингредиента
                compositePart.Power *= 0.8f;

                effects.Add(compositePart);
            }
            else
            {
                effects.Add(newEffect);
                totalEffects.Add(newEffect);
            }
        }
        // Если остался только один эффект
        if (effects.Count == 1)
        {
            // Если один эффект преобразовался в составной, а другой был уничтожен
            if (totalEffects.Count == 2)
            {
                return PotionEffectFactory.CreateCompositeEffect(0, 0, totalEffects);
            }
            return effects[0];
        }
        // Если все эффекты саомустранились 
        else if (effects.Count == 0) return null;

        return PotionEffectFactory.CreateCompositeEffect(0, 0, effects);
    }
}
