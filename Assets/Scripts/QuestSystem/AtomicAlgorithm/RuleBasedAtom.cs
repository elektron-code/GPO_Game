using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuestAtom", menuName = "Quest System/Atom")]
public class RuleBasedAtom : ScriptableObject
{
    public AtomType atomType;
    public string displayName;

    // Создать экземпляр шага с конкретными параметрами
    public AtomStep CreateStep(string target, int count)
    {
        Debug.Log($"RuleBasedAtom.CreateStep({target}, {count}) âûçâàí");

        try
        {
            var step = new AtomStep
            {
                atom = this,
                targetName = target,
                requiredCount = count,
                currentCount = 0,
            };
                Debug.Log($"Шаг создан: {step.description}");
            return step;
        }

        catch (System.Exception e)
        {
            Debug.LogError($"Îøèáêà ïðè ñîçäàíèè øàãà: {e.Message}");
            return null;
        }
    }
}
