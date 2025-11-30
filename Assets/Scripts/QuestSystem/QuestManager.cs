using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Управляет квестами
/// </summary>
public class QuestManager : MonoBehaviour
{
    /// <summary>
    /// Singleton instance для глобального доступа к менеджеру
    /// </summary>
    public static QuestManager Instance { get; private set; }

    /// <summary>
    /// Список активных квестов
    /// </summary>
    public List<QuestBase> activeQuests = new List<QuestBase>();

    public List<QuestBase> quests = new List<QuestBase>();

    public System.Action<QuestBase> OnQuestAdded;
    public System.Action<QuestBase> OnQuestCompleted;

    /// <summary>
    /// Инициализация Singleton при создании объекта
    /// </summary>
    private void Awake()
    {
        // Реализация паттерна Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Сохраняем между сценами
        }
        else
        {
            Destroy(gameObject); // Уничтожаем дубликаты
        }
        Debug.Log("QuestManager initialized!");
    }

    /// <summary>
    /// Добавляет квест в список доступных квестов.
    /// </summary>
    /// <param name="quest">Квест для принятия</param>
    public void AcceptQuest(QuestBase quest)
    {
        // Проверяем что квест еще не был принят или завершен
        if (quest.Status != QuestStatus.Completed && !activeQuests.Contains(quest))
        {
            activeQuests.Add(quest); // Добавляем в активные
        }
    }

    /// <summary>
    /// Удаляет квест из списка активных.
    /// </summary>
    /// <param name="questID">ID квеста для завершения</param>
    public void DeleteActiveQuest()
    {
        for (int i = activeQuests.Count - 1; i >= 0; i--)
        {
            if (activeQuests[i].Status == QuestStatus.Completed)
            {
                activeQuests.RemoveAt(i); 
            }
        }
    }

    /// <summary>
    /// Завершает квест
    /// </summary>
    public void CompleteQuest()
    {
        foreach (QuestBase quest in activeQuests)
        {
            if (quest.CheckCompletion())
            {
                quest.Status = QuestStatus.Completed;

                Debug.Log($"{quest.Status}, {quest.QuestDescription}");
            }
        }
    }

    /*
    /// <summary>
    /// Выдает все положенные награды за выполнение квеста
    /// </summary>
    /// <param name="quest">Квест для выдачи наград</param>
    private void GiveRewards(QuestBase quest)
    {
        // Выдача опыта (предполагается что есть система статистики игрока)
        PlayerStats.Instance.AddExperience(quest.experienceReward);

        // Выдача золота
        PlayerStats.Instance.AddGold(quest.goldReward);

        // Выдача предметных наград
        foreach (var item in quest.itemRewards)
        {
            InventoryController.Instance.AddItem(item, 1);
        }
    }
    */

    /// <summary>
    /// Проверяет, пустой ли список активных квестов
    /// </summary>
    /// <returns>true, если пуст. false, если не пуст</returns>
    public bool IsListEmpty()
    {
        if (activeQuests.Count > 0)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
