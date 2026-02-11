using System;

/// <summary>
/// Вычисляет значения по формуле.
/// </summary>
public static class FormulaCalculator
{
    /// <summary>
    /// Возвращает значение посчитанное по переданной формуле.
    /// </summary>
    /// <param name="formula"></param>
    /// <param name="firstValue"></param>
    /// <param name="secondValue"></param>
    /// <returns></returns>
    public static float CalculateValue(EffectFormula formula, float firstValue, float secondValue)
    {
        return formula.Type switch
        {
            EffectFormula.FormulaType.Multiply => firstValue * secondValue,
            EffectFormula.FormulaType.Sum => firstValue + secondValue,
            EffectFormula.FormulaType.Min => Math.Min(firstValue, secondValue),
            EffectFormula.FormulaType.Max => Math.Max(firstValue, secondValue),
            EffectFormula.FormulaType.Average => firstValue * secondValue / 2,
            EffectFormula.FormulaType.MaxPlusHalfMin => firstValue + (secondValue / 2),
        };
    }
}
