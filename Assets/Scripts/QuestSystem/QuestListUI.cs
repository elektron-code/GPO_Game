using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Отвечает за отображение информации о квесте на панеле
/// доступных активных квестов.
/// </summary>
public class QuestListUI : MonoBehaviour
{
    /// <summary>
    /// Объект, на котором будут размещаться кнопки.
    /// </summary>
    [SerializeField] private Transform questListParent;
    
    /// <summary>
    /// Префаб кнопки.
    /// </summary>
    [SerializeField] private GameObject questButtonPrefab;

    /// <summary>
    /// Описание квеста.
    /// </summary>
    [SerializeField] private TMP_Text _questDescription;

    /// <summary>
    /// Детали прогресса квеста.
    /// </summary>
    [SerializeField] private TMP_Text _questDetails;

    /// <summary>
    /// Словарь, который хранит в совокупности квест и его кнопку.
    /// </summary>
    private Dictionary<QuestBase, QuestButton> questButtonMap = new Dictionary<QuestBase, QuestButton>();

    /// <summary>
    /// Флаг для инициализаций объектов.
    /// </summary>
    private bool isInitialized = false;

    /// <summary>
    /// Список активных квестов.
    /// </summary>
    public GameObject QuestsList;

    private void Start()
    {
        Initialize();
        ClearQuestDescription();
    }

    /// <summary>
    /// Инициализирует существующие квесты.
    /// </summary>
    private void Initialize()
    {
        if (isInitialized) return;

        // Проверяем необходимые компоненты
        if (questListParent == null)
        {
            Debug.Log("QuestListParent не назначен в инспекторе!", this);
            return;
        }

        if (questButtonPrefab == null)
        {
            Debug.Log("QuestButtonPrefab не назначен в инспекторе!", this);
            return;
        }

        if (QuestManager.Instance == null)
        {
            Debug.Log("QuestManager instance не найден!");
            return;
        }

        // Подписываемся на события
        QuestManager.Instance.OnQuestAdded += OnQuestAdded;
        QuestManager.Instance.OnQuestCompleted += OnQuestCompleted;
        QuestManager.Instance.OnQuestsLoaded += RefreshQuestList;

        // Инициализируем существующие квесты
        RefreshQuestList();
        isInitialized = true;
    }

    /// <summary>
    /// Добавляет кнопку для созданного квеста.
    /// </summary>
    /// <param name="quest"></param>
    private void OnQuestAdded(QuestBase quest)
    {
        if (!isInitialized) return;

        // Создаем кнопку только если ее еще нет и квест активный
        if (!questButtonMap.ContainsKey(quest) && quest.Status == QuestStatus.Active)
        {
            CreateQuestButton(quest);
        }
        ClearQuestDescription();
    }

    /// <summary>
    /// Убирает кнопку для завершенного квеста.
    /// </summary>
    /// <param name="quest"></param>
    private void OnQuestCompleted(QuestBase quest)
    {
        if (!isInitialized) return;
        RemoveQuestButton(quest);
        ClearQuestDescription();
    }

    /// <summary>
    /// Обновляет данные на списке активных квестов.
    /// </summary>
    public void RefreshQuestList()
    {
        if (!isInitialized) return;

        // Очищаем существующие кнопки
        ClearAllQuestButtons();

        // Создаем кнопки для активных квестов
        var activeQuests = QuestManager.Instance.ActiveQuests;
        foreach (var quest in activeQuests)
        {
            if (quest != null && quest.Status == QuestStatus.Active)
            {
                CreateQuestButton(quest);
            }
        }
    }

    /// <summary>
    /// Создает кнопку квеста.
    /// </summary>
    /// <param name="quest"></param>
    private void CreateQuestButton(QuestBase quest)
    {
        if (quest == null || questButtonMap.ContainsKey(quest)) return;

        // Проверяем что префаб и родитель все еще валидны
        if (questButtonPrefab == null || questListParent == null)
        {
            Debug.LogError("Не могу создать кнопку квеста: префаб или родитель уничтожены!");
            return;
        }

        try
        {
            GameObject buttonObj = Instantiate(questButtonPrefab, questListParent);
            QuestButton questButton = buttonObj.GetComponent<QuestButton>();

            if (questButton != null)
            {
                questButton.Initialize(quest);
                questButtonMap[quest] = questButton;
            }
            else
            {
                Debug.LogError("QuestButton компонент не найден на префабе кнопки!");
                Destroy(buttonObj);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Ошибка при создании кнопки квеста: {e.Message}");
        }
    }

    /// <summary>
    /// Удаляет кнопку квеста.
    /// </summary>
    /// <param name="quest"></param>
    private void RemoveQuestButton(QuestBase quest)
    {
        if (quest == null || !questButtonMap.ContainsKey(quest)) return;

        QuestButton questButton = questButtonMap[quest];
        if (questButton != null && questButton.gameObject != null)
        {
            Destroy(questButton.gameObject);
        }
        questButtonMap.Remove(quest);
    }

    /// <summary>
    /// Уничтожает все кнопки квестов.
    /// </summary>
    private void ClearAllQuestButtons()
    {
        foreach (var kvp in questButtonMap)
        {
            if (kvp.Value != null && kvp.Value.gameObject != null)
            {
                Destroy(kvp.Value.gameObject);
            }
        }
        questButtonMap.Clear();
    }

    /// <summary>
    /// Очищает описание квеста.
    /// </summary>
    private void ClearQuestDescription()
    {
        _questDescription.text = "";
    }

    private void ClearQuestDetails()
    {
        _questDetails.text = "";
    }

    private void OnDestroy()
    {
        // Отписываемся от событий при уничтожении
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestAdded -= OnQuestAdded;
            QuestManager.Instance.OnQuestCompleted -= OnQuestCompleted;
        }
    }

    // Метод для принудительной переинициализации если нужно
    public void Reinitialize()
    {
        isInitialized = false;
        Initialize();
    }

    /// <summary>
    /// Закрывает окно квестов.
    /// </summary>
    public void CloseBoard()
    {
        QuestsList.SetActive(false);
        ClearQuestDescription();
        ClearQuestDetails();
        GameStateController.Instance.SwitchState(GameState.Exploring);
    }

}
