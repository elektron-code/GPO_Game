using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class EffectFormula
{
    public enum FormulaType { Sum, Multiply, Average, Max, Min, MaxPlusHalfMin, None }
    public FormulaType Type;
}

[System.Serializable]
public class PrimaryInteraction
{
    [Header("Входные атрибуты")]
    public IngredientAttribute Attribute1;
    public IngredientAttribute Attribute2;

    [Header("Результирующий эффект")]
    [Tooltip("Имя класса эффекта (например, 'RegenerationEffect')")]
    public string ResultEffectClassName;

    [Header("Формулы вычисления")]
    public EffectFormula PowerFormula;
    public EffectFormula DurationFormula;
    public bool IsCalculateDuration;
}

[System.Serializable]
public class ModificationRule
{
    [Header("Модифициуремый эффект")]
    public string ModifiedEffectClassName;

    [Header("Модифицирующий атрибут")]
    public IngredientAttribute ModifierAttribute;

    [Header("Формулы вычисления")]
    public EffectFormula PowerFormula;
    public EffectFormula DurationFormula;
    public bool IsCalculateDuration;

    [Tooltip("Новый эффект")]
    public string ResultEffectClassName;
}

[System.Serializable]
public class BaseEffectDefinition
{
    public IngredientAttribute Attribute;

    [Tooltip("Имя класса эффекта для одиночного атрибута")]
    public string ResultEffectClassName;

    [Header("Формулы вычисления")]
    public EffectFormula PowerFormula;
}

[CreateAssetMenu(fileName = "AlchemyRules", menuName = "Alchemy/Alchemy Rules")]
public class AlchemyRules : ScriptableObject
{
    public List<PrimaryInteraction> PrimaryInteractions = new List<PrimaryInteraction>();
    public List<ModificationRule> ModificationRules = new List<ModificationRule>();
    public List<BaseEffectDefinition> BaseEffects = new List<BaseEffectDefinition>();
}