using UnityEngine;

/// <summary>
/// Конкретная реализация квеста на сбор предметов
/// Наследует базовый функционал и добавляет специфичную логику
/// </summary>
[CreateAssetMenu(fileName = "CollectQuest", menuName = "Quests/CollectQuest")]
public class CollectQuest : QuestBase
{
    // Какой предмет нужно собирать.
    public Item TargetItem { get; set; }

    // Сколько предметов требуется собрать
    public int RequiredAmount { get; set; }

    // Текущее количество собранных предметов
    public int CurrentAmount { get; set; }
    
    public CollectQuest()
    {
        QuestName = "Сбор предметов";
    }

    /// <summary>
    /// Проверяет достаточно ли предметов в инвентаре для завершения квеста
    /// Автоматически обновляет текущий прогресс
    /// </summary>
    public override bool CheckCompletion()
    {
        // Получаем контроллер инвентаря из сцены
        var inventory = FindObjectOfType<InventoryController>();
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
}
