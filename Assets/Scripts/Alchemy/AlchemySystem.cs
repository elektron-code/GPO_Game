using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Реализует логику создания объекта <see cref="Potion"/>.
/// </summary>
public class AlchemySystem
{
    private readonly AlchemyRules _rules;
    private readonly string _pathToPotionIcon; //нужно задать путь

    public AlchemySystem(AlchemyRules rules)
    {
        _rules = rules;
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
        if (effect is CompositeEffect composite)
        {
            List<PotionEffect> effects = new List<PotionEffect>();
            foreach (var compositePart in composite.GetEffects())
            {
                PotionEffect newEffect = BrewPotion (compositePart, ingredient);
                if (newEffect is CompositeEffect)
                {
                    effects.Add(compositePart);
                }
                else
                {
                    effects.Add(newEffect);
                }
            }
            return PotionEffectFactory.CreateCompositeEffect(0,0, effects);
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
            (rule.PowerFormula, effect.GetPower, ingredient.Power);
        if (rule.IsCalculateDuration)
        {
            duration = FormulaCalculator.CalculateValue
                (rule.DurationFormula, effect.GetDuration, ingredient.Power);
        }

        // Собираем эффект 
        PotionEffect resultEffect = PotionEffectFactory.CreateEffect
            (rule.NewEffectClassName, power, duration);

        return resultEffect;
    }

    /// <summary>
    /// Создаёт объект <see cref="Potion"/> на основе переденного <see cref="PotionEffect"/>.
    /// Если такой <see cref="Potion"/> уже был когла-либо создан, то создавать не будет.
    /// </summary>
    /// <param name="resultEffect"></param>
    /// <returns>Id необходимого <see cref="Potion"/>.</returns>
    public string CreatePotion(PotionEffect resultEffect)
    {
        // Вычисляем параметры для создаваемого Potion
        string id = PotionDataGenerator.GenerateId(resultEffect);
        string name = PotionDataGenerator.GenerateName(resultEffect);
        string description = PotionDataGenerator.GenerateDescription(resultEffect);
        Color color = PotionDataGenerator.GenerateColor(resultEffect);

        // Проверяем, создавалось ли уже зелье с таким эффектом
        if (ItemController.Instance.GetItem(id) != null)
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

}
