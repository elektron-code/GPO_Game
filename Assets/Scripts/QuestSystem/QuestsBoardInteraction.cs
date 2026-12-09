using System.Collections.Generic;
using TMPro;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;

/// <summary>
/// Обрабатывает взаимодействие с доской квестой.
/// </summary>
public class QuestsBoardInteraction : MonoBehaviour, ISaveable
{
    /// <summary>
    /// Список квестов, предлагаемых на доске
    /// </summary>
    private List<QuestBase> availableQuests = new List<QuestBase>();

    /// <summary>
    /// Ссылка на менеджер экономики.
    /// </summary>
    [Inject] private EconomyManager _economyManager;

    /// <summary>
    /// Ссылка на сервис сохранения/загрузки.
    /// </summary>
    [Inject] private ISaveLoadService _saveLoadService;

    /// <summary>
    /// Ссылка на генератор
    /// </summary>
    public QuestGenerator questGenerator;

    /// <summary>
    /// Описание для панели первого квеста
    /// </summary>
    public TMP_Text QuestDescription1;

    /// <summary>
    /// Описание для панели второго квеста
    /// </summary>
    public TMP_Text QuestDescription2;

    /// <summary>
    /// Описание для панели третьего квеста
    /// </summary>
    public TMP_Text QuestDescription3;

    /// <summary>
    /// Объект доски с объявлениями
    /// </summary>
    public GameObject QuestsBoard;

    /// <summary>
    /// Панели с описанием и кнопками для каждого квеста.
    /// </summary>
    public GameObject QuestTable1;
    public GameObject QuestTable2;
    public GameObject QuestTable3;

    /// <summary>
    /// Кнопки, принимащюе квест.
    /// </summary>
    public Button AcceptButton1;
    public Button AcceptButton2;
    public Button AcceptButton3;

    private void Start()
    {
        if (_saveLoadService != null)
        {
            _saveLoadService.Register(this);
        }

        //Debug.Log("ЭТО ЭКОНОМИ МЕНЕДЖЕР: " + _economyManager);
        AcceptButton1.onClick.AddListener(() => AcceptClicked(1));
        AcceptButton2.onClick.AddListener(() => AcceptClicked(2));
        AcceptButton3.onClick.AddListener(() => AcceptClicked(3));

        if(_economyManager != null)
        {
            //Debug.Log("Ne null");
        }
        else
        {
            Debug.Log("null");
        }
    }

    private void OnDestroy()
    {
        if (_saveLoadService != null)
        {
            _saveLoadService.Unregister(this);
        }
    }

    private void OnMouseDown()
    {
        if (Input.GetMouseButtonDown(0))
        {
            OpenQuestBoard();
        }
    }

    /// <summary>
    /// Открывает доску квестов и управляет всей логикой
    /// </summary>
    private void OpenQuestBoard()
    {
        QuestsBoard.SetActive(true);
        ResetQuestTables();

        // Проверяем выполнение активных квестов
        CheckActiveQuestsCompletion();

        // Генерируем новые квесты если нужно
        if (ShouldGenerateNewQuests())
        {
            GenerateNewQuests();
        }

        // Обновляем UI доски
        UpdateQuestBoardUI();
    }

    /// <summary>
    /// Определяет нужно ли генерировать новые квесты
    /// </summary>
    private bool ShouldGenerateNewQuests()
    {
        // Генерируем если нет квестов на доске или все квесты завершены
        return availableQuests.Count == 0 || AreAllQuestsCompleted();
    }

    /// <summary>
    /// Проверяет все ли квесты на доске завершены
    /// </summary>
    private bool AreAllQuestsCompleted()
    {
        foreach (var quest in availableQuests)
        {
            if (quest != null && quest.Status != QuestStatus.Completed)
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Генерирует новые квесты для доски
    /// </summary>
    private void GenerateNewQuests()
    {
        availableQuests.Clear();

        availableQuests = questGenerator.GenerateQuests();

        foreach (var quest in availableQuests)
        {
            Debug.Log($"Создан квест для доски: {quest.QuestDescription}");
        }
    }

    /// <summary>
    /// Проверяет выполнение активных квестов
    /// </summary>
    private void CheckActiveQuestsCompletion()
    {
        bool anyQuestCompleted = false;

        for (int i = QuestManager.Instance.ActiveQuests.Count - 1; i >= 0; i--)
        {
            QuestBase quest = QuestManager.Instance.ActiveQuests[i];

            if (quest.Status == QuestStatus.Active)
            {
                switch (quest)
                {
                    case CollectQuest collectQuest:
                        if (InventoryController.Instance.HasEnoughItems(
                            collectQuest.TargetItem.ID, collectQuest.RequiredAmount))
                        {
                            quest.Status = QuestStatus.Completed;
                            InventoryController.Instance.RemoveItem(
                                collectQuest.TargetItem.ID, collectQuest.RequiredAmount);

                            _economyManager.AddCoins(collectQuest.RewardAmount.Coins);

                            QuestManager.Instance.OnQuestCompleted?.Invoke(quest);
                            anyQuestCompleted = true;

                            Debug.Log($"Квест выполнен: {quest.QuestDescription}");
                        }
                        break;

                    case KillQuest killQuest:
                        if (killQuest.CheckCompletion())
                        {
                            quest.Status = QuestStatus.Completed;

                            _economyManager.AddCoins(killQuest.RewardAmount.Coins);

                            QuestManager.Instance.OnQuestCompleted?.Invoke(quest);

                            anyQuestCompleted = true;

                            Debug.Log($"Квест выполнен: {quest.QuestDescription}");
                        }
                        break;
                    case ReachQuest reachQuest:
                        if (reachQuest.CheckCompletion())
                        {
                            quest.Status = QuestStatus.Completed;

                            _economyManager.AddCoins(reachQuest.RewardAmount.Coins);

                            QuestManager.Instance.OnQuestCompleted?.Invoke(quest);

                            anyQuestCompleted = true;

                            Debug.Log($"Квест выполнен: {quest.QuestDescription}");
                        }
                        else
                        {
                            Debug.Log("CheckCompletion у reachQuest не сработал");
                        }
                            break;
                    case MultiStepQuest multiStepQuest:
                        HandleMultiStepQuestCompletion(quest, ref anyQuestCompleted);
                        break;
                }
            }
        }

        if (anyQuestCompleted)
        {
            QuestManager.Instance.DeleteActiveQuest();
        }
    }

    private void HandleMultiStepQuestCompletion(QuestBase quest, ref bool anyQuestCompleted)
    {
        if (quest is MultiStepQuest multiStepQuest)
        {
            bool anyStepHandedIn = false;

            // 1. Проверяем и пытаемся сдать каждый шаг по отдельности
            foreach (var step in multiStepQuest.Steps)
            {
                // Если этот шаг уже был сдан ранее, пропускаем его
                if (step.IsCompleted) continue;

                bool canCompleteStep = false;

                switch (step.Atom.atomType)
                {
                    case AtomType.COLLECT:
                        if (InventoryController.Instance.HasEnoughItems(step.targetItem.ID, step.requiredCount))
                        {
                            // Забираем предметы сразу при сдаче шага
                            InventoryController.Instance.RemoveItem(step.targetItem.ID, step.requiredCount);
                            canCompleteStep = true;
                        }
                        break;
                    case AtomType.ELIMINATE:
                        if (step.CheckCompletion()) canCompleteStep = true;
                        break;
                    case AtomType.REACH:
                        if (step.CheckReached()) canCompleteStep = true;
                        break;
               
                }
                // Если условия выполнены, официально "сдаем" этот шаг
                if (canCompleteStep)
                {
                    step.IsCompleted = true;
                    anyStepHandedIn = true;
                    Debug.Log($"Сдан шаг: {step.description}");
                }
                else
                {
                    break;
                }
            }

            // 2. Проверяем, сданы ли ТЕПЕРЬ абсолютно все шаги в квесте
            bool allStepsCompleted = true;
            foreach (var step in multiStepQuest.Steps)
            {
                if (!step.IsCompleted)
                {
                    allStepsCompleted = false;
                    break;
                }
            }

            // 3. Завершаем квест, если все шаги сданы
            if (allStepsCompleted)
            {
                multiStepQuest.CompleteMultiStepQuest();
                quest.Status = QuestStatus.Completed;

                _economyManager.AddCoins(multiStepQuest.RewardAmount.Coins);

                QuestManager.Instance.OnQuestCompleted?.Invoke(quest);
                anyQuestCompleted = true;

                Debug.Log($"Составной квест полностью выполнен: {quest.QuestDescription}");
            }
            else if (anyStepHandedIn)
            {
                // Если мы сдали только часть, квест остается активным.
                // ЗДЕСЬ нужно вызвать обновление твоего UI, чтобы текст квеста перерисовался.
                // QuestManager.Instance.OnQuestUpdated?.Invoke(quest); // Раскомментируй, если есть такое событие
                Debug.Log($"Часть шагов сдана, но квест {quest.QuestDescription} еще активен.");
            }
        }

    }

    /// <summary>
    /// Сбрасывает видимость всех таблиц квестов
    /// </summary>
    private void ResetQuestTables()
    {
        QuestTable1.SetActive(true);
        QuestTable2.SetActive(true);
        QuestTable3.SetActive(true);
    }

    /// <summary>
    /// Присваивает описания квестов панелям с описанием квестов.
    /// </summary>
    public void AssignQuestTextToPanels(List<QuestBase> quests)
    {
        // Панель 1
        if (quests.Count > 0 && quests[0] != null)
        {
            QuestDescription1.text = quests[0].QuestDescription;
            QuestTable1.SetActive(quests[0].Status == QuestStatus.NotAccepted);
        }
        else
        {
            QuestDescription1.text = "Нет квеста";
            QuestTable1.SetActive(false);
        }

        // Панель 2
        if (quests.Count > 1 && quests[1] != null)
        {
            QuestDescription2.text = quests[1].QuestDescription;
            QuestTable2.SetActive(quests[1].Status == QuestStatus.NotAccepted);
        }
        else
        {
            QuestDescription2.text = "Нет квеста";
            QuestTable2.SetActive(false);
        }

        // Панель 3
        if (quests.Count > 2 && quests[2] != null)
        {
            QuestDescription3.text = quests[2].QuestDescription;
            QuestTable3.SetActive(quests[2].Status == QuestStatus.NotAccepted);
        }
        else
        {
            QuestDescription3.text = "Нет квеста";
            QuestTable3.SetActive(false);
        }
    }

    /// <summary>
    /// Обновляет UI доски квестов
    /// </summary>
    private void UpdateQuestBoardUI()
    {
        AssignQuestTextToPanels(availableQuests);
    }

    /// <summary>
    /// Закрывает окно квестов.
    /// </summary>
    public void CloseBoard()
    {
        QuestsBoard.SetActive(false);
    }

    /// <summary>
    /// Обрабатывает нажатие кнопок "Принять".
    /// </summary>
    public void AcceptClicked(int questNumber)
    {
        // Проверяем что индекс существует
        if (questNumber < 1 || questNumber > availableQuests.Count)
            return;

        int questIndex = questNumber - 1;
        QuestBase selectedQuest = availableQuests[questIndex];

        // Проверяем что квест еще не принят
        if (selectedQuest.Status != QuestStatus.NotAccepted)
        {
            Debug.LogWarning("Этот квест уже принят!");
            return;
        }

        // добавялем в список активных
        QuestManager.Instance.AcceptQuest(selectedQuest);

        selectedQuest.Status = QuestStatus.Active;
        QuestManager.Instance.OnQuestAdded?.Invoke(selectedQuest);

        // Обновляем UI
        UpdateQuestBoardUI();

        Debug.Log($"Принят квест: {selectedQuest.QuestDescription}");

        Debug.Log("Активные квесты после принятия:");
        for (int i = 0; i < QuestManager.Instance.ActiveQuests.Count; i++)
        {
            Debug.Log($"{i}. {QuestManager.Instance.ActiveQuests[i].QuestDescription} (Status: {QuestManager.Instance.ActiveQuests[i].Status})");
        }
    }

    public void SaveData(GameData data)
    {
        // Сохраняем текущие сгенерированные квесты на доске
        data.QuestSaveData.BoardAvailableQuests = new List<QuestBase>(availableQuests);
    }

    public void LoadData(GameData data)
    {
        if (data.QuestSaveData != null && data.QuestSaveData.BoardAvailableQuests != null)
        {
            // Загружаем квесты
            availableQuests = new List<QuestBase>(data.QuestSaveData.BoardAvailableQuests);

            // Перерисовываем доску
            UpdateQuestBoardUI();
        }
    }

}