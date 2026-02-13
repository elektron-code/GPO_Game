using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MultiStepQuest : QuestBase
{
    public List<AtomStep> steps = new List<AtomStep>();
    public int currentStepIndex = 0;
    public bool isAtomic = false;
    public string generationMethod; // "RULES" или "RANDOM"
    public bool isCompleted = false;

    public AtomStep GetCurrentStep()
    {
        if (currentStepIndex < steps.Count)
            return steps[currentStepIndex];
        return null;
    }

    public bool IsStepCompleted(int stepIndex)
    {
        if (stepIndex < 0 || stepIndex >= steps.Count) return false;
        return steps[stepIndex].IsCompleted;
    }

    // Проверка завершения текущего шага
    public bool CheckCurrentStepCompletion()
    {
        var step = GetCurrentStep();
        if (step == null) return false;
        return step.IsCompleted;
    }

    // Переход к следующему шагу
    public bool MoveToNextStep()
    {
        currentStepIndex++;

        if (currentStepIndex < steps.Count)
        {
            return true; // Есть еще шаги
        }
        else
        {
            // Все шаги выполнены
            isCompleted = true;
            return false;
        }
    }

    // Переопределяем описание для отображения
    public string GetDisplayDescription()
    {
        if (steps.Count == 0) return QuestDescription;

        var currentStep = GetCurrentStep();
        if (currentStep != null)
        {
            string progress = $" ({currentStep.currentCount}/{currentStep.requiredCount})";
            return currentStep.description + progress;
        }

        return $"Многошаговый квест [{steps.Count} шагов]";
    }

    // Для UI: получить описание всех шагов
    public string GetFullDescription()
    {
        string result = $"<b>{QuestName}</b>\n";

        for (int i = 0; i < steps.Count; i++)
        {
            string status = "○";
            if (i < currentStepIndex) status = "✓";
            else if (i == currentStepIndex) status = "▶";

            string progress = (i == currentStepIndex) ?
                $" ({steps[i].currentCount}/{steps[i].requiredCount})" : "";

            result += $"{i + 1}. {status} {steps[i].description}{progress}\n";
        }

        return result;
    }
    public override bool CheckCompletion()
    {
        throw new System.NotImplementedException();
    }
}
