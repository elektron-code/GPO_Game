using UnityEngine;
using System.Collections.Generic;
using VContainer;

/// <summary>
/// Реализует логику создания объекта <see cref="Potion"/>.
/// </summary>
public class AlchemySystem
{
    [Inject] private readonly AlchemyRules _rules;
    [Inject] private readonly EffectParams _params;
    [Inject] private readonly StatusEffectLevelConfig _levelConfig;
    [Inject] private IItemCatalog _itemCatalog;

    /// <summary>
    /// Создаёт объект <see cref="Potion"/> на основе переденного <see cref="StatusEffect"/>.
    /// Если такой <see cref="Potion"/> уже был когла-либо создан, то создавать не будет.
    /// </summary>
    /// <param name="resultEffect"></param>
    /// <returns>Id необходимого <see cref="Potion"/>.</returns>
    public string CreatePotion(StatusEffect resultEffect)
    {
        if (resultEffect == null) return null;

        // Вычисляем параметры для создаваемого Potion
        string id = PotionDataGenerator.GenerateId(resultEffect);
        string name = PotionDataGenerator.GenerateName(resultEffect);
        string description = PotionDataGenerator.GenerateDescription(resultEffect);
        string pathToIcon = PotionDataGenerator.GetIconPath(resultEffect);
        Color color = PotionDataGenerator.GenerateColor(resultEffect);
        
        // Проверяем, создавалось ли уже зелье с таким эффектом
        Item item = _itemCatalog.GetItem(id);
        if (item != null)
        {
            return id;
        }

        // Если нет - то создаём это зелье
        Potion resultPotion = new Potion
            (id, name, description, pathToIcon, true, resultEffect, color);

        //Сохраняем в базу предметов и в JSON файл
        _itemCatalog.AddNewPotion(resultPotion);

        return id;
    }

    /// <summary>
    /// Создаёт объект <see cref="StatusEffect"/> из переданного ингредиента.
    /// </summary>
    /// <param name="firstIngredient"></param>
    /// <param name="secondIngredient"></param>
    /// <returns>Созданный <see cref="StatusEffect"/>.</returns>
    public StatusEffect BrewPotion(Ingredient ingredient)
    {
        // Ищем правило для одиночного атрибута
        BaseEffectDefinition rule = _rules.BaseEffects.Find(
            r => r.Attribute == ingredient.Attribute
        );

        if (rule == null)
        {
            return null;
        }

        // Вычисляем параметры для создания эффекта
        float basePower = ingredient.Power;
        PotionLevel level = _levelConfig.GetLevel(basePower);
        EffectParameter param = _params.GetParams(rule.ResultEffectClassName, level);

        // Собираем эффект 
        StatusEffect resultEffect = StatusEffectFactory.CreateEffect
            (rule.ResultEffectClassName, param.Duration, param.Power, basePower, level);

        return resultEffect;
    }

    /// <summary>
    /// Создаёт объект <see cref="StatusEffect"/> из переданных ингредиентов.
    /// </summary>
    /// <param name="firstIngredient"></param>
    /// <param name="secondIngredient"></param>
    /// <returns>Созданный <see cref="StatusEffect"/>.</returns>
    public StatusEffect BrewPotion(Ingredient firstIngredient, Ingredient secondIngredient)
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

        // Вычисляем параметры для создания эффекта
        float basePower = firstIngredient.Power + secondIngredient.Power;
        PotionLevel level = _levelConfig.GetLevel(basePower);
        EffectParameter param = _params.GetParams(rule.ResultEffectClassName, level);

        // Собираем эффект 
        StatusEffect resultEffect = StatusEffectFactory.CreateEffect
            (rule.ResultEffectClassName, param.Duration, param.Power, basePower, level);

        return resultEffect;
    }

    /// <summary>
    /// Создаёт объект <see cref="StatusEffect"/> модифицируя уже готовый эффект переданным ингредиентом.
    /// </summary>
    /// <param name="firstIngredient"></param>
    /// <param name="secondIngredient"></param>
    /// <returns>Созданный <see cref="StatusEffect"/>.</returns>
    public StatusEffect BrewPotion(StatusEffect effect, Ingredient ingredient)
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

        float basePower = effect.BasePower + ingredient.Power;
        PotionLevel level = _levelConfig.GetLevel(basePower);
        EffectParameter param = _params.GetParams(rule.ResultEffectClassName, level);

        // Собираем эффект 
        StatusEffect resultEffect = StatusEffectFactory.CreateEffect
            (rule.ResultEffectClassName, param.Duration, param.Power, basePower, level);

        return resultEffect;
    }

    /// <summary>
    /// Создаёт объект <see cref="CompositeEffect"/> из двух эффектов.
    /// </summary>
    /// <param name="effect1"></param>
    /// <param name="effect2"></param>
    /// <returns></returns>
    public StatusEffect BrewPotion(StatusEffect effect1, StatusEffect effect2)
    {
        if (effect1 == null) { return null; }
        if (effect2 == null) { return null; }
        List<StatusEffect> effects = new List<StatusEffect> { effect1, effect2 };

        // Ищем правило для создания эффекта
        CompositionRule rule = _rules.CompositeRules.Find(
            r => r.FirstEffect == effect1.GetType().Name &&
            r.SecondEffect == effect2.GetType().Name
        );

        if (rule == null)
        {
            return null;
        }

        // Передаём в конструктор нули - конструктор сам рассчитает все значения.
        return StatusEffectFactory.CreateCompositeEffect(0, 0, 0, 0, effects);
    }

    /// <summary>
    /// Проводит преобразования над <see cref="CompositeEffect"/>.
    /// </summary>
    /// <param name="ingredient"></param>
    /// <param name="composite"></param>
    /// <returns> Новый <see cref="CompositeEffect"/> если на выходе получили 2 эффекта.
    /// Новый <see cref="StatusEffect"/> если на выходе получили 1 эффект.
    /// null если на выходе нету эффектов.</returns>
    private StatusEffect ModifyCompositeEffect(Ingredient ingredient, CompositeEffect composite)
    {
        // Список из которого будем собирать новый эффект
        List<StatusEffect> effects = new List<StatusEffect>();

        // Список по которому смотрим, сколько всего эффектов у нас получилось
        // Используется в том случае, если один эффект преобразовался в составной, 
        // а другой был уничтожен
        List<StatusEffect> totalEffects = new List<StatusEffect>();

        // Проходимся по каждому эффекту
        foreach (var compositePart in composite.GetEffects())
        {
            // Преобразовываем
            StatusEffect newEffect = BrewPotion(compositePart, ingredient);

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
                return StatusEffectFactory.CreateCompositeEffect(0, 0, 0, 0, totalEffects);
            }
            return effects[0];
        }
        // Если все эффекты саомустранились 
        else if (effects.Count == 0) return null;

        return StatusEffectFactory.CreateCompositeEffect(0, 0, 0, 0, effects);
    }
}
