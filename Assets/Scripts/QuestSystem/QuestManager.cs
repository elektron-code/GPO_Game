using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using VContainer;

/// <summary>
/// Управляет квестами.
/// </summary>
public class QuestManager : MonoBehaviour, ISaveable
{
    /// <summary>
    /// Префаб точки.
    /// </summary>
    [SerializeField]
    private GameObject _reachPointPrefab;

    /// <summary>
    /// Ссылка на сервис сохранения/загрузки.
    /// </summary>
    [Inject] private ISaveLoadService _saveLoadService;

    /// <summary>
    /// Singleton instance для глобального доступа к менеджеру.
    /// </summary>
    public static QuestManager Instance { get; private set; }

    /// <summary>
    /// Возвращает список активных квестов.
    /// </summary>
    public List<QuestBase> ActiveQuests { get; set; } = new List<QuestBase>();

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
    /// Событие для UI, чтобы он полностью очистил старый список и отрисовал новый
    /// </summary>
    public System.Action OnQuestsLoaded;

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
        //Debug.Log("QuestManager initialized!");
    }

    private void Start()
    {
        if (_saveLoadService != null)
        {
            _saveLoadService.Register(this);
        }
    }

    private void OnDestroy()
    {
        if (_saveLoadService != null)
        {
            _saveLoadService.Unregister(this);
        }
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
            // Если квест - ReachQuest, то спавним для него точку
            if (quest is ReachQuest reachQuest && !reachQuest.IsReached)
            {
                reachQuest.Target = SpawnReachPoint(reachQuest.TargetPosition);
            }

            // Также для шага REACH MultiStepQuest. 
            else if (quest is MultiStepQuest multiStepQuest)
            {
                foreach (var step in multiStepQuest.Steps)
                {
                    if (step.Atom.atomType == AtomType.REACH && !step.IsReached)
                    {
                        step.target = SpawnReachPoint(step.targetPosition);
                    }
                }
            }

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

    /// <summary>
    /// Создает объект ReachPoint на сцене.
    /// </summary>
    /// <returns>ReachPoint.</returns>
    public ReachPoint SpawnReachPoint(Vector2 position)
    {
        if (_reachPointPrefab != null)
        {
            GameObject pointObj = Instantiate(_reachPointPrefab, position, Quaternion.identity);
            var point = pointObj.GetComponent<ReachPoint>();
            point.PointName = "Пункт назначения";
            return point;
        }
        else
        {
            //Debug.Log("reachPointPrefab равен null");
            return null;
        }
    }

    /// <summary>
    /// Реализует метод сохранения интерфейса ISaveable.
    /// </summary>
    /// <param name="data"></param>
    public void SaveData(GameData data)
    {
        // Передаем текущие активные квесты
        data.QuestSaveData.ActiveQuests = new List<QuestBase>(ActiveQuests);
    }

    /// <summary>
    /// Реализует метод загрузки интерфейса ISaveable.
    /// </summary>
    /// <param name="data"></param>
    public void LoadData(GameData data)
    {
        if (data.QuestSaveData != null && data.QuestSaveData.ActiveQuests != null)
        {
            // Восстанавливаем список со всеми сохраненными прогрессами и шагами
            ActiveQuests = new List<QuestBase>(data.QuestSaveData.ActiveQuests);

            foreach (var quest in ActiveQuests)
            {
                if (_reachPointPrefab != null)
                {
                    // Воссоздаем физический объект точки на сцене по сохраненным координатам
                    if (quest is ReachQuest reachQuest && !reachQuest.IsReached)
                    {
                        reachQuest.Target = SpawnReachPoint(reachQuest.TargetPosition);
                    }
                    else if (quest is MultiStepQuest multiStepQuest)
                    {
                        foreach (var step in multiStepQuest.Steps)
                        {
                            if (step.Atom.atomType == AtomType.REACH && !step.IsReached)
                            {
                                step.target = SpawnReachPoint(step.targetPosition);
                            }
                        }
                    }
                }

                quest.Initialize();
            }

            // Вызываем событие, чтобы обновить UI
            OnQuestsLoaded?.Invoke();
        }
    }
}
