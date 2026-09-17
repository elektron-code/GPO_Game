using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Управляет квестами.
/// </summary>
public class QuestManager : MonoBehaviour
{
    /// <summary>
    /// Singleton instance для глобального доступа к менеджеру.
    /// </summary>
    public static QuestManager Instance { get; private set; }

    /// <summary>
    /// Возвращает список активных квестов.
    /// </summary>
    public List<QuestBase> ActiveQuests { get; } = new List<QuestBase>();

    /// <summary>
    /// Событие принятия квеста.
    /// </summary>
    public System.Action<QuestBase> OnQuestAdded;

    /// <summary>
    /// Событие выполнения квеста.
    /// </summary>
    public System.Action<QuestBase> OnQuestCompleted;

    /// <summary>
    /// Событие достижения точки для ReachQuest.
    /// </summary>
    public static System.Action<ReachPoint> OnReached;

    /// <summary>
    /// Событие убийства противника.
    /// </summary>
    public static System.Action<string> OnEnemyKilled;

    /// <summary>
    /// Инициализация Singleton при создании объекта
    /// </summary>
    private void Awake()
    {
        //OnReached += MarkTargetReached;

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
        if (quest.Status != QuestStatus.Completed && !ActiveQuests.Contains(quest))
        {
            quest.Initialize();
            ActiveQuests.Add(quest); // Добавляем в активные
        }
    }

    /// <summary>
    /// Удаляет квест из списка активных.
    /// </summary>
    /// <param name="questID">ID квеста для завершения</param>
    public void DeleteActiveQuest()
    {
        for (int i = ActiveQuests.Count - 1; i >= 0; i--)
        {
            if (ActiveQuests[i].Status == QuestStatus.Completed)
            {
                ActiveQuests[i].Dispose();
                ActiveQuests.RemoveAt(i);
            }
        }
    }
}
