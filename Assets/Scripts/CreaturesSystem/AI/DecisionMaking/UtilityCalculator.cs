using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Вычисляет итоговую оценку действия на основе его Considerations.
/// </summary>
public static class UtilityCalculator
{
    /// <summary>
    /// Перемножает оценки всех факторов действия.
    /// </summary>
    /// <param name="considerations">Факторы, участвующие в оценке действия.</param>
    /// <param name="context">Контекст существа.</param>
    /// <param name="currentState">Текущее состояние существа.</param>
    /// <returns>Итоговая оценка действия в диапазоне от 0 до 1.</returns>
    public static float Calculate(
        IReadOnlyList<ConsiderationDefinition> considerations,
        CreatureStateContext context,
        ICreatureState currentState)
    {
        if (considerations == null || considerations.Count == 0)
            return 0f;

        float score = 1f;

        foreach (ConsiderationDefinition consideration in considerations)
        {
            if (consideration == null)
                return 0f;

            float value = consideration.Evaluate(context, currentState);
            score *= Mathf.Clamp01(value);

            if (score <= 0f)
                return 0f;
        }

        return score;
    }
}