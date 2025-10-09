using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class QuestManager : MonoBehaviour
{
    /// <summary>
    /// Singleton instance для глобального доступа к менеджеру
    /// </summary>
    public static QuestManager Instance { get; private set; }

    // Хранилища для разных состояний квестов
    private List<QuestBase> activeQuests = new List<QuestBase>();
    //private Dictionary<string, QuestBase> completedQuests = new Dictionary<string, QuestBase>();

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
    /// Добавляет квест в список активных и меняет его статус
    /// </summary>
    /// <param name="quest">Квест для принятия</param>
    public void AcceptQuest(QuestBase quest)
    {
        // Проверяем что квест еще не был принят или завершен
        if (quest.status != QuestStatus.Completed)
        {
            //quest.status = QuestStatus.Active; // Меняем статус
            activeQuests.Add(quest); // Добавляем в активные
        }
    }

    /// <summary>
    /// Удаляет квест из списка активных.
    /// </summary>
    /// <param name="questID">ID квеста для завершения</param>
    public void CompleteQuest()
    {
        for (int i = 0; i < activeQuests.Count; i++)
        {
            if (activeQuests[i].status == QuestStatus.Completed)
            {
                activeQuests.RemoveAt(i);
                
            }
        }
    }

    /// <summary>
    /// Завершает квест
    /// </summary>
    /// <param name="questID">ID квеста для сдачи</param>
    public void TurnInQuest()
    {
        foreach (QuestBase quest in activeQuests)
        {
            if (quest.CheckCompletion())
            {
                quest.status = QuestStatus.Completed;

                Debug.Log(quest.status);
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
    /// Проверяет есть ли активный квест с указанным ID
    /// </summary>
    public bool HasActiveQuest()
    {
        foreach (var quest in activeQuests)
        {
            if (quest.status == QuestStatus.Active)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Проверяет был ли уже завершен квест с указанным ID
    /// </summary>
    public bool HasCompletedQuest()
    {
        foreach (var quest in activeQuests)
        {
            if (quest.status == QuestStatus.Completed)
            {
                return true;
            }
        }
        return false;
    }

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
