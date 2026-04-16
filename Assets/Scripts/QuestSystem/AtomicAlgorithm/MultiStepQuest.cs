using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Описывает многошаговый квест.
/// </summary>
public class MultiStepQuest : QuestBase
{
    /// <summary>
    /// Список шагов.
    /// </summary>
    public List<AtomStep> steps = new List<AtomStep>();

    /// <summary>
    /// Индекс текщего шага.
    /// </summary>
    public int currentStepIndex = 0;

    public string generationMethod; // "RULES" или "RANDOM"

    /// <summary>
    /// Флаг, который показывает выполнен ли квест.
    /// </summary>
    public bool isCompleted = false;

    /// <summary>
    /// Возвращает текущий шаг.
    /// </summary>
    /// <returns></returns>
    public AtomStep GetCurrentStep()
    {
        if (currentStepIndex < steps.Count)
            return steps[currentStepIndex];
        return null;
    }

    /// <summary>
    /// Переходит к следующему шагу.
    /// </summary>
    /// <returns></returns>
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

    /// <summary>
    /// Подписывает объект класса на события.
    /// </summary>
    public override void Initialize()
    {
        InventoryController.Instance.OnItemAdded += ItemAdded;
        InventoryController.Instance.OnItemDrop += ItemDropped;
        QuestManager.OnEnemyKilled += EnemyKilled;
        QuestManager.OnReached += PointReached;
        Debug.LogError("Вызван Initialize в MultiStepQuest");
    }

    /// <summary>
    /// Отписывает объект класса от событий.
    /// </summary>
    public override void Dispose()
    {
        InventoryController.Instance.OnItemAdded -= ItemAdded;
        InventoryController.Instance.OnItemDrop -= ItemDropped;
        QuestManager.OnEnemyKilled -= EnemyKilled;
        QuestManager.OnReached -= PointReached;
        Debug.LogError("Вызван Dispose в MultiStepQuest");
    }

    /// <summary>
    /// Увеличивает прогресс шага квеста в зависимости
    /// от типа шага.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо добавить.</param>
    /// <param name="step">Шаг квеста, которому обновляем прогресс.</param>
    public override void AddProgress(int amount, AtomStep step)
    {
        switch (step.atom.atomType)
        {
            case AtomType.COLLECT:
                step.currentCount += amount;
                if (step.CheckCompletion())
                {
                    step.currentCount = step.requiredCount;
                }
                break;

            case AtomType.ELIMINATE:
                if (step.CheckCompletion()) return;
                step.currentCount += amount;
                break;
            case AtomType.REACH:
                step.currentCount += amount;
                break;
        }
    }

    /// <summary>
    /// Увеличивает прогресс шага квеста в зависимости
    /// от типа шага.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо добавить.</param>
    public override void AddProgress(int amount)
    {
        AtomStep currentStep = GetCurrentStep();

        switch (currentStep.atom.atomType)
        {
            case AtomType.COLLECT:
        
                currentStep.currentCount += amount;

                if (currentStep.CheckCompletion())
                {
                    currentStep.currentCount = currentStep.requiredCount;

                    return;
                }
                break;

            case AtomType.ELIMINATE:
                
                if (currentStep.CheckCompletion())
                {
                    return;
                }
                currentStep.currentCount += amount;
                break;
        }
    }

    /// <summary>
    /// Уменьшает прогресс шага квеста в зависимости.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо уменьшить.</param>
    public override void RemoveProgress(int amount)
    {
        AtomStep currentStep = GetCurrentStep();

        if (currentStep.currentCount - amount >= 0)
        {
            currentStep.currentCount -= amount;
        }
        else
        {
            currentStep.currentCount = 0;
        }
    }

    /// <summary>
    /// Уменьшает прогресс шага квеста.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо уменьшить.</param>
    /// <param name="step">Шаг квеста.</param>
    public override void RemoveProgress(int amount, AtomStep step)
    {
        if (step.currentCount - amount >= 0)
        {
            step.currentCount -= amount;
        }
        else
        {
            step.currentCount = 0;
        }
    }

    /// <summary>
    /// Обновляет прогресс при шага при добавлении
    /// предмета в инвентарь.
    /// </summary>
    /// <param name="itemID">ID добавляемого предмета.</param>
    /// <param name="amount">Количество предмета.</param>
    private void ItemAdded(string itemID, int amount)
    {
        foreach (var step in steps)
        {
            if (step.IsCompleted)
            {
                continue;
            }

            if (step.atom.atomType == AtomType.COLLECT &&
                itemID == step.targetItem.ID)
            {
                AddProgress(amount, step);
            }
        }
        
    }

    /// <summary>
    /// Обновляет прогресс при шага при выбрасывании
    /// предмета из инвентаря.
    /// </summary>
    /// <param name="itemID">ID добавляемого предмета.</param>
    /// <param name="amount">Количество предмета.</param>
    private void ItemDropped(string itemID, int amount)
    {
        foreach (var step in steps)
        {
            if (step.IsCompleted)
            {
                continue;
            }

            if (step.atom.atomType == AtomType.COLLECT &&
                itemID == step.targetItem.ID)
            {
                RemoveProgress(amount, step);
            }
        }
    }

    /// <summary>
    /// Обновляет прогресс при шага при устранении врага.
    /// </summary>
    /// <param name="enemyID"></param>
    private void EnemyKilled(string enemyID)
    {

        foreach (var step in steps)
        {
            if (step.IsCompleted) continue; // Игнорируем уже сданные шаги

            if (step.atom.atomType == AtomType.ELIMINATE && step.enemyTarget.enemyID == enemyID)
            {
                AddProgress(1, step);
            }
        }
    }

    /// <summary>
    /// Обновляет прогресс шага при достижении точки.
    /// </summary>
    private void PointReached()
    {
        foreach (var step in steps)
        {
            if (step.atom.atomType == AtomType.REACH)
            {
                AddProgress(1, step);
            }
        }
    }

    /// <summary>
    /// Возвращает описание для прогресса шага квеста.
    /// </summary>
    /// <returns></returns>
    public override string GetProgressString()
    {
        _progress = "\n";
        foreach (var step in steps)
        {
            switch (step.atom.atomType)
            {
                case AtomType.COLLECT:

                    var inventory = FindObjectOfType<InventoryController>();
                    if (inventory != null)
                    {
                        // Запрашиваем количество нужного предмета в инвентаре
                        int itemCount = inventory.GetItemCount(step.targetItem.ID);
                        // Обновляем текущий прогресс (не больше требуемого)
                        step.currentCount = Mathf.Min(itemCount, step.requiredCount);
                    }
                    _progress += $"Собери {step.requiredCount} {step.targetItem.Name}\t " +
                        $"{step.currentCount}/{step.requiredCount}" + "\n";
                    break;
                case AtomType.ELIMINATE:
                    _progress += $"Устрани {step.requiredCount} {step.enemyTarget.enemyName}\t " +
                        $"{step.currentCount}/{step.requiredCount}" + "\n";
                    break;
                case AtomType.REACH:
                    _progress += $"Достигни точки        {step.currentCount}/1" + "\n";
                    break;
            }

            QuestStepState questStepState = QuestStepState.Normal;

            if (step.IsCompleted)
            {
                questStepState = QuestStepState.Completed;
            }
            else if (step.CheckCompletion())
            {
                questStepState = QuestStepState.ReadyToHandIn;
            }

            _progress = QuestUIHelper.WrapColor(_progress, questStepState);
        }
        return _progress;
    }

    /// <summary>
    /// Проверяет выполнены ли условия завершения квеста.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="System.NotImplementedException"></exception>
    public override bool CheckCompletion()
    {
        throw new System.NotImplementedException();
    }
}
