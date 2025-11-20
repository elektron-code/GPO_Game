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
    /// Текущий предлагаемый квест
    /// </summary>
    private CollectQuest collectQuest;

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

    private List<QuestBase> currentBoardQuests = new List<QuestBase>();

    private void Start()
    {
        AcceptButton1.onClick.AddListener(() => AcceptClicked(1));
        AcceptButton2.onClick.AddListener(() => AcceptClicked(2));
        AcceptButton3.onClick.AddListener(() => AcceptClicked(3));
    }

    private void OnMouseDown()
    {
        if (QuestManager.Instance.IsListEmpty())
        {
            currentBoardQuests.Clear(); // Очищаем старые квесты
            for (int i = 0; i < 3; i++)
            {
                collectQuest = questGenerator.GenerateCollectQuest();

                QuestManager.Instance.AcceptQuest(collectQuest);

                currentBoardQuests.Add(collectQuest); // Сохраняем ссылку

                Debug.Log($"Создан квест: {collectQuest.QuestDescription}");
            }

            SetActiveForQuestTables();
        }

        if (Input.GetMouseButtonDown(0))
        {
            QuestsBoard.SetActive(true);

            if (QuestManager.Instance.IsListEmpty())
            {
                return;
            }

            else
            {
                List<QuestBase> questsToCheck = QuestManager.Instance.activeQuests;

                for (int i = QuestManager.Instance.activeQuests.Count - 1; i >= 0; i--)
                {
                    QuestBase quest = QuestManager.Instance.activeQuests[i];

                    if (quest.Status == QuestStatus.Active)
                    {
                        switch (quest)
                        {
                            case CollectQuest collectQuest:
                                if (InventoryController.Instance.HasEnoughItems(collectQuest.TargetItem.ID,
                                 collectQuest.RequiredAmount))
                                {
                                    quest.Status = QuestStatus.Completed;

                                    InventoryController.Instance.RemoveItem(collectQuest.TargetItem.ID,
                                    collectQuest.RequiredAmount);

                                    QuestManager.Instance.OnQuestCompleted?.Invoke(quest);

                                }
                                break;
                        }
                    }
                }

                QuestManager.Instance.DeleteActiveQuest();

                if (QuestManager.Instance.IsListEmpty())
                {
                    currentBoardQuests.Clear(); // Очищаем старые квесты
                    for (int i = 0; i < 3; i++)
                    {
                        collectQuest = questGenerator.GenerateCollectQuest();

                        QuestManager.Instance.AcceptQuest(collectQuest);

                        currentBoardQuests.Add(collectQuest); // Сохраняем ссылку

                        Debug.Log($"Создан квест: {collectQuest.QuestDescription}");
                    }

                    SetActiveForQuestTables();
                }

                AssignQuestTextToPanels(currentBoardQuests);

                for (int i = 0; i < QuestManager.Instance.activeQuests.Count; i++)
                {
                    Debug.Log($"Оставшиеся квесты после выполнения" +
                        $"{i}. {QuestManager.Instance.activeQuests[i].QuestDescription}");
                }
            }

        }

    }

    /// <summary>
    /// Устанавливает SetActive на true для всех QuestTables.
    /// </summary>
    private void SetActiveForQuestTables()
    {
        QuestTable1.SetActive(true);
        QuestTable2.SetActive(true);
        QuestTable3.SetActive(true);
    }

    /// <summary>
    /// Присваивает описания квестов панелям с описанием квестов.
    /// </summary>
    /// <param name="activeQuests"></param>
    public void AssignQuestTextToPanels(List<QuestBase> quests)
    {
        if (quests.Count > 0) QuestDescription1.text = quests[0].QuestDescription;
        if (quests.Count > 1) QuestDescription2.text = quests[1].QuestDescription;
        if (quests.Count > 2) QuestDescription3.text = quests[2].QuestDescription;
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
        if (questNumber < 1 || questNumber > currentBoardQuests.Count)
            return;

        int questIndex = questNumber - 1; // Переводим в 0-based индекс

        switch (questNumber)
        {

            case 1:
                QuestTable1.SetActive(false);
                currentBoardQuests[0].Status = QuestStatus.Active;
                QuestManager.Instance.OnQuestAdded?.Invoke(currentBoardQuests[0]);
                break;
            case 2:
                QuestTable2.SetActive(false);
                currentBoardQuests[1].Status = QuestStatus.Active;
                QuestManager.Instance.OnQuestAdded?.Invoke(currentBoardQuests[1]);
                break;
            case 3:
                QuestTable3.SetActive(false);
                currentBoardQuests[2].Status = QuestStatus.Active;
                QuestManager.Instance.OnQuestAdded?.Invoke(currentBoardQuests[2]);
                break;
        }

        for (int i = 0; i < QuestManager.Instance.activeQuests.Count; i++)
        {
            Debug.Log($"{i}. {QuestManager.Instance.activeQuests[i].QuestDescription}");
        }
    }

}
