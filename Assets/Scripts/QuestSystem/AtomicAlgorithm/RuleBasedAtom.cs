using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Описывает атом для многошагового квеста.
/// </summary>
[CreateAssetMenu(fileName = "NewQuestAtom", menuName = "Quest System/Atom")]
public class RuleBasedAtom : ScriptableObject
{
    /// <summary>
    /// Тип атома.
    /// </summary>
    public AtomType atomType;

    /// <summary>
    /// Создает экземпляр шага с конкретными параметрами.
    /// </summary>
    /// <param name="count"></param>
    /// <returns></returns>
    public AtomStep CreateStep(int count)
    {
        Debug.Log($"RuleBasedAtom.CreateStep( {count}) âûçâàí");

        try
        {
            var step = new AtomStep
            {
                atom = this,
                requiredCount = count,
                currentCount = 0,
            };
                Debug.Log($"Шаг создан: {step.description}");
            return step;
        }

        catch (System.Exception e)
        {
            Debug.LogError($"Шаг не создан: {e.Message}");
            return null;
        }
    }
}
