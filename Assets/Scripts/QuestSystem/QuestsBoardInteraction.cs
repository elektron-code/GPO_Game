using System.Collections.Generic;
using TMPro;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Обрабатывает взаимодействие с доской квестой.
/// </summary>
public class QuestsBoardInteraction : MonoBehaviour
{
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

    /// <summary>
    /// Список квестов, предлагаемых на доске
    /// </summary>
    private List<QuestBase> availableQuests = new List<QuestBase>();

    private void Start()
    {
        AcceptButton1.onClick.AddListener(() => AcceptClicked(1));
        AcceptButton2.onClick.AddListener(() => AcceptClicked(2));
        AcceptButton3.onClick.AddListener(() => AcceptClicked(3));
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

        for (int i = QuestManager.Instance.activeQuests.Count - 1; i >= 0; i--)
        {
            QuestBase quest = QuestManager.Instance.activeQuests[i];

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

                            QuestManager.Instance.OnQuestCompleted?.Invoke(quest);
                            anyQuestCompleted = true;

                            Debug.Log($"Квест выполнен: {quest.QuestDescription}");
                        }
                        break;

                    case KillQuest killQuest:
                        if (killQuest.CheckCompletion())
                        {
                            quest.Status = QuestStatus.Completed;

                            QuestManager.Instance.OnQuestCompleted?.Invoke(quest);

                            anyQuestCompleted = true;

                            Debug.Log($"Квест выполнен: {quest.QuestDescription}");
                        }
                        break;
                    case ReachQuest reachQuest:
                        if (reachQuest.CheckCompletion())
                        {
                            quest.Status = QuestStatus.Completed;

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

    private bool CheckStepCompletion(AtomStep step)
    {
        switch (step.atom.atomType)
        {
            case AtomType.COLLECT:
                if (InventoryController.Instance.HasEnoughItems
                    (step.targetItem.ID, step.requiredCount))
                {
                    InventoryController.Instance.RemoveItem(
                        step.targetItem.ID,
                        step.requiredCount);

                    Debug.Log($"Шаг выполнен: " + $"{step.description}");
                    return true;
                }
                else
                {
                    return false;
                }

            case AtomType.ELIMINATE:
                if (step.CheckCompletion())
                {
                    Debug.Log($"Шаг выполнен: " +
                        $"{step.description}");
                    return true;
                }
                else
                {
                    return false;
                }
            case AtomType.REACH:
                if (step.CheckReached())
                {
                    Debug.Log($"Шаг выполнен: " +
                        $"{step.description}");
                    return true;
                }
                else
                {
                    return false;
                }
                    default:
                Debug.LogWarning($"Неизвестный тип атома: {step.atom.atomType}");
                return false;
        }
    }

    private void HandleMultiStepQuestCompletion(QuestBase quest, ref bool anyQuestCompleted)
    {
        if (quest is MultiStepQuest multiStepQuest)
        {
            // Флаг для продолжения проверки
            bool continueChecking = true;

            // Цикл будет проверять шаги ПОКА они выполняются
            while (continueChecking && multiStepQuest.Status != QuestStatus.Completed)
            {
                var currentStep = multiStepQuest.GetCurrentStep();

                if (currentStep == null)
                {
                    Debug.LogWarning($"У квеста " +
                        $"{multiStepQuest.QuestDescription} нет активных шагов");
                    return;
                }

                // Проверяем выполнение в зависимости от типа атома
                bool stepCompleted = CheckStepCompletion(currentStep);

                if (stepCompleted)
                {
                    // Шаг выполнен - переходим к следующему
                    bool hasMoreSteps = multiStepQuest.MoveToNextStep();

                    if (!hasMoreSteps)
                    {
                        quest.Status = QuestStatus.Completed;

                        QuestManager.Instance.OnQuestCompleted?.Invoke(quest);

                        anyQuestCompleted = true;

                        Debug.Log($"Квест выполнен: {quest.QuestDescription}");

                        continueChecking = false; // Выходим из цикла
                    }
                    else
                    {
                        // ЕСТЬ ЕЩЕ ШАГИ - продолжаем проверять
                        Debug.Log($"Перешли к следующему шагу");
                    }
                }
                else
                {
                    // Текущий шаг НЕ выполнен - выходим из цикла
                    continueChecking = false;

                    // Можем показать прогресс
                    if (currentStep.currentCount > 0)
                    {
                        Debug.Log($"Прогресс шага: {currentStep.currentCount}" +
                            $"/{currentStep.requiredCount}");
                    }
                }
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
        for (int i = 0; i < QuestManager.Instance.activeQuests.Count; i++)
        {
            Debug.Log($"{i}. {QuestManager.Instance.activeQuests[i].QuestDescription} (Status: {QuestManager.Instance.activeQuests[i].Status})");
        }
    }

}