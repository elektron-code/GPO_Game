using UnityEngine;

/// <summary>
/// Конкретная реализация квеста на сбор предметов
/// Наследует базовый функционал и добавляет специфичную логику
/// </summary>
[CreateAssetMenu(fileName = "CollectQuest", menuName = "Quests/CollectQuest")]
public class CollectQuest : QuestBase
{
    [Header("Collect Quest Specific")]
    public Item targetItem;       // Какой предмет нужно собирать
    public int requiredAmount;    // Сколько предметов требуется собрать
    public int currentAmount;     // Текущее количество собранных предметов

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
            int itemCount = inventory.GetItemCount(targetItem.ID);
            // Обновляем текущий прогресс (не больше требуемого)
            currentAmount = Mathf.Min(itemCount, requiredAmount);
            // Возвращаем true если собрано достаточно
            return itemCount >= requiredAmount;
        }
        return false; // Если инвентарь не найден, возвращаем false
    }

    /// <summary>
    /// Генерирует строку с текущим прогрессом сбора
    /// Формат: "Соберите 10 дерева (5/10)"
    /// </summary>
    public override string GetProgressDescription()
    {
        return $"{questDescription} ({currentAmount}/{requiredAmount})";
    }
}
