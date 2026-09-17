using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Описывает многошаговый квест.
/// </summary>
public class MultiStepQuest : QuestBase
{
    /// <summary>
    /// Флаг, который показывает выполнен ли квест.
    /// </summary>
    private bool _isCompleted = false;

    /// <summary>
    /// Возвращает флаг, который показывает выполнен ли квест.
    /// </summary>
    public bool IsCompleted => _isCompleted;

    /// <summary>
    /// Список шагов.
    /// </summary>
    public List<AtomStep> Steps { get; } = new List<AtomStep>();

    /// <summary>
    /// Обновляет прогресс при шага при добавлении
    /// предмета в инвентарь.
    /// </summary>
    /// <param name="itemID">ID добавляемого предмета.</param>
    /// <param name="amount">Количество предмета.</param>
    private void ItemAdded(string itemID, int amount)
    {
        foreach (var step in Steps)
        {
            AtomStep activeStep = GetCurrentStep();
            if (activeStep == null) return; // Все шаги пройдены

            // Обновляем прогресс, только если активный шаг требует сбора ИМЕННО этого предмета
            if (activeStep.Atom.atomType == AtomType.COLLECT && itemID == activeStep.targetItem.ID)
            {
                AddProgress(amount, activeStep);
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
        AtomStep activeStep = GetCurrentStep();
        if (activeStep == null) return;

        if (activeStep.Atom.atomType == AtomType.COLLECT && itemID == activeStep.targetItem.ID)
        {
            RemoveProgress(amount, activeStep);
        }
    }

    /// <summary>
    /// Обновляет прогресс при шага при устранении врага.
    /// </summary>
    /// <param name="enemyID"></param>
    private void EnemyKilled(string enemyID)
    {
        AtomStep activeStep = GetCurrentStep();
        if (activeStep == null) return; // Все шаги уже пройдены

        // Проверяем, что ТЕКУЩИЙ активный шаг требует убийства ИМЕННО этого врага
        if (activeStep.Atom.atomType == AtomType.ELIMINATE && activeStep.enemyTarget.enemyID == enemyID)
        {
            AddProgress(1, activeStep);
        }
    }

    /// <summary>
    /// Обновляет прогресс шага при достижении точки.
    /// </summary>
    private void PointReached(ReachPoint reachedPoint)
    {
        AtomStep activeStep = GetCurrentStep();
        if (activeStep == null) return;

        if (activeStep.Atom.atomType == AtomType.REACH &&
            activeStep.targetPosition == reachedPoint)
        {
            activeStep.IsReached();
            AddProgress(1, activeStep);
        }
    }

    /// <summary>
    /// Присваивает флагу завершения квеста значение true.
    /// </summary>
    public void CompleteMultiStepQuest()
    {
        _isCompleted = true;
    }

    /// <summary>
    /// Возвращает текущий шаг.
    /// </summary>
    /// <returns></returns>
    public AtomStep GetCurrentStep()
    {
        foreach (var step in Steps)
        {
            // Если шаг уже официально сдан на доске - пропускаем
            if (step.IsCompleted)
                continue;

            // Если условия шага выполнены (например, собрано дерево или убиты слаймы), 
            // он готов к сдаче. Пропускаем его, чтобы открыть доступ к следующему шагу!
            if (step.CheckCompletion())
                continue;

            // Мы нашли первый шаг, условия которого ЕЩЕ НЕ выполнены.
            return step;
        }

        return null; // Все шаги выполнены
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
        switch (step.Atom.atomType)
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

        switch (currentStep.Atom.atomType)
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
    /// Возвращает описание для прогресса шага квеста.
    /// </summary>
    /// <returns></returns>
    public override string GetProgressString()
    {
        _progress = "\n";

        // Флаг, который показывает, можно ли вообще выполнять текущий шаг в цикле.
        // Изначально первый шаг всегда доступен.
        bool isStepUnlocked = true;

        foreach (var step in Steps)
        {
            // Если очередь дошла до этого шага, опрашиваем инвентарь
            if (isStepUnlocked)
            {
                if (step.Atom.atomType == AtomType.COLLECT)
                {
                    //var inventory = FindObjectOfType<InventoryController>();
                    var inventory = UnityEngine.Object.FindObjectOfType<InventoryController>();
                    if (inventory != null)
                    {
                        int itemCount = inventory.GetItemCount(step.targetItem.ID);
                        step.currentCount = Mathf.Min(itemCount, step.requiredCount);
                    }
                }
            }
            else
            {
                // Если шаг еще заблокирован (предыдущие не сданы/не выполнены),
                // искусственно держим его прогресс на нуле для отображения
                step.currentCount = 0;
            }

            // Формируем текст прогресса
            switch (step.Atom.atomType)
            {
                case AtomType.COLLECT:
                    _progress += $"Собери {step.requiredCount} {step.targetItem.Name}\t {step.currentCount}/{step.requiredCount}\n";
                    break;
                case AtomType.ELIMINATE:
                    _progress += $"Устрани {step.requiredCount} {step.enemyTarget.enemyName}\t {step.currentCount}/{step.requiredCount}\n";
                    break;
                case AtomType.REACH:
                    _progress += $"Достигни точки        {step.currentCount}/1\n";
                    break;
            }

            QuestStepState questStepState = QuestStepState.Normal;

            // Раскрашиваем шаг
            if (step.IsCompleted)
            {
                // Если сдан на доске - серый
                questStepState = QuestStepState.Completed;
            }
            else if (isStepUnlocked && step.CheckCompletion())
            {
                // Если шаг разблокирован и условия выполнены - зеленый
                questStepState = QuestStepState.ReadyToHandIn;
            }

            _progress = QuestUIHelper.WrapColor(_progress, questStepState);

            // Блокируем следующие шаги
            if (!step.IsCompleted && !step.CheckCompletion())
            {
                isStepUnlocked = false;
            }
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
