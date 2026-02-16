using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuestAtom", menuName = "Quest System/Atom")]
public class RuleBasedAtom : ScriptableObject
{
    public AtomType atomType;
    public string displayName;

    [TextArea(2, 4)]
    public string descriptionTemplate = "Собери {0} {1}";

    // Правила: какие атомы могут следовать ПОСЛЕ этого
    public List<AtomType> allowedNextAtoms = new List<AtomType>();

    // Правила: какие атомы могут быть ДО этого (опционально)
    public List<AtomType> allowedPreviousAtoms = new List<AtomType>();

    // Создать экземпляр шага с конкретными параметрами
    public AtomStep CreateStep(string target, int count)
    {
        Debug.Log($"RuleBasedAtom.CreateStep({target}, {count}) âûçâàí");
        Debug.Log($"descriptionTemplate: {descriptionTemplate}");

        try
        {
            var step = new AtomStep
            {
                atom = this,
                targetName = target,
                requiredCount = count,
                currentCount = 0,
                description = string.Format(descriptionTemplate, count, target)
            };

            /*if (step.atom.atomType == AtomType.COLLECT)
            {
                step.targetItem = ItemController.Instance.GetItem(target);
            }
            else if (step.atom.atomType == AtomType.REACH)
            {
                step.targetPosition = 
            }*/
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
