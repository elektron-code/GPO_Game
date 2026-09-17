using UnityEngine;

/// <summary>
/// Конкретная реализация квеста на сбор предметов
/// Наследует базовый функционал и добавляет специфичную логику
/// </summary>
public class CollectQuest : QuestBase
{
    /// <summary>
    /// Возвращает и задает предмет, который надо собрать.
    public Item TargetItem { get; set; }

    /// <summary>
    /// Создает экземпляр класса <see cref="CollectQuest".>
    /// </summary>
    public CollectQuest()
    {
        QuestName = "Сбор предметов";
    }

    /// <summary>
    /// Обновляет прогресс квеста при добавлении
    /// предмета в инвентарь.
    /// </summary>
    /// <param name="itemID">ID добавляемого предмета.</param>
    /// <param name="amount">Количество предмета.</param>
    private void ItemAdded(string itemID, int amount)
    {
        if (itemID == TargetItem.ID)
        {
            AddProgress(amount);
            Debug.LogError("ItemAdded вызвался");
        }
        Debug.LogError("Квест услышал подбор предмета с ID: " + TargetItem.ID);
    }

    /// <summary>
    /// Обновляет прогресс квеста при выбрасывании
    /// предмета из инвентаря.
    /// </summary>
    /// <param name="itemID">ID добавляемого предмета.</param>
    /// <param name="amount">Количество предмета.</param>
    private void ItemDropped(string itemID, int amount)
    {
        if (itemID == TargetItem.ID)
        {
            RemoveProgress(amount);
            Debug.LogError("ItemAdded вызвался");
        }
        Debug.LogError("Квест услышал подбор предмета с ID: " + TargetItem.ID);
    }

    /// <summary>
    /// Проверяет достаточно ли предметов в инвентаре для завершения квеста.
    /// Автоматически обновляет текущий прогресс.
    /// </summary>
    public override bool CheckCompletion()
    {
        var inventory = UnityEngine.Object.FindObjectOfType<InventoryController>();
        if (inventory != null)
        {
            // Запрашиваем количество нужного предмета в инвентаре
            int itemCount = inventory.GetItemCount(TargetItem.ID);
            // Обновляем текущий прогресс (не больше требуемого)
            CurrentAmount = Mathf.Min(itemCount, RequiredAmount);

            // Возвращаем true если собрано достаточно
            return itemCount >= RequiredAmount;
        }
        return false; // Если инвентарь не найден, возвращаем false
    }

    /// <summary>
    /// Увеличивает прогресс квеста.
    /// </summary>
    /// <param name="amount">Количество, которое нужно добавить.</param>
    public override void AddProgress(int amount)
    {
        CurrentAmount += amount;

        if (_isCompleted)
        {
            CurrentAmount = RequiredAmount;
            return;
        }

        Debug.LogError("Вызван AddProgress в CollectQuest");
    }

    /// <summary>
    /// Уменьшает прогресс квеста.
    /// </summary>
    /// <param name="amount">Количество, которое нужно уменьшить.</param>
    public override void RemoveProgress(int amount)
    {
        if (CurrentAmount - amount >= 0)
        {
            CurrentAmount -= amount;
        }
        else
        {
            CurrentAmount = 0;
        }
    }

    /// <summary>
    /// Подписывает объект класса на события.
    /// </summary>
    public override void Initialize()
    {
        InventoryController.Instance.OnItemAdded += ItemAdded;
        InventoryController.Instance.OnItemDrop += ItemDropped;
        Debug.LogError("Вызван Initialize в CollectQuest");
    }

    /// <summary>
    /// Отписывает объект класса от событий.
    /// </summary>
    public override void Dispose()
    {
        InventoryController.Instance.OnItemAdded -= ItemAdded;
        InventoryController.Instance.OnItemDrop -= ItemDropped;
        Debug.LogError("Вызван Dispose в CollectQuest"); ;
    }

    /// <summary>
    /// Возвращает описание для прогресса шага квеста.
    /// </summary>
    /// <returns></returns>
    public override string GetProgressString()
    {
        QuestStepState questState = QuestStepState.Normal;

        if (CheckCompletion())
        {
            questState = QuestStepState.ReadyToHandIn;
        }

        _progress = $"Собери {RequiredAmount} {TargetItem.Name}\t {CurrentAmount}/{RequiredAmount}";

        return QuestUIHelper.WrapColor(_progress, questState);
    }

    /// <summary>
    /// Увеличивает прогресс шага квеста.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо добавить.</param>
    /// <param name="step">Шаг квеста, которому обновляем прогресс.</param>
    /// <exception cref="System.NotImplementedException"></exception>
    public override void AddProgress(int amount, AtomStep step)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Уменьшает прогресс шага квеста.
    /// </summary>
    /// <param name="amount">Количество, которое необходимо уменьшить.</param>
    /// <param name="step">Шаг квеста.</param>
    public override void RemoveProgress(int amount, AtomStep step)
    {
        throw new System.NotImplementedException();
    }
}
