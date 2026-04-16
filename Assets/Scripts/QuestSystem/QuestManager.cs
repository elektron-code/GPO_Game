using System;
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

    public System.Action<QuestBase> OnQuestAdded;
    public System.Action<QuestBase> OnQuestCompleted;
    public static System.Action OnReached;
    public static System.Action<string> OnEnemyKilled;

    /// <summary>
    /// Инициализация Singleton при создании объекта
    /// </summary>
    private void Awake()
    {
        OnReached += MarkTargetReached;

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

    private void MarkTargetReached()
    {
        for (int i = activeQuests.Count - 1; i >= 0; i--)
        {
            if (activeQuests[i] is ReachQuest reachQuest)
            {
                reachQuest.IsReachedTrue();
            }
            else if (activeQuests[i] is MultiStepQuest multiStepQuest)
            {
                foreach (var step in multiStepQuest.steps)
                {
                    if (step.atom.atomType == AtomType.REACH)
                    {
                        step.IsReachedTrue();
                    }
                }
            }
        }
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
            quest.Initialize();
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
                activeQuests[i].Dispose();
                activeQuests.RemoveAt(i);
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
