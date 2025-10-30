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
    /// Объект InventoryController
    /// </summary>
    //[SerializeField] private InventoryController inventoryController;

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

    private void Start()
    {
        AcceptButton1.onClick.AddListener(() => AcceptClicked(1));
        AcceptButton2.onClick.AddListener(() => AcceptClicked(2));
        AcceptButton3.onClick.AddListener(() => AcceptClicked(3));

        /*
        if (QuestManager.Instance.IsListEmpty())
        {
            for (int i = 0; i < 3; i++)
            {
                currentQuest = questGenerator.GenerateCollectQuest();

                currentQuest.Status = QuestStatus.NotAccepted;

                QuestManager.Instance.AcceptQuest(currentQuest);

                Debug.Log($"Создан квест: {currentQuest.QuestDescription}");
            }

            List<QuestBase> activeQuests = QuestManager.Instance.activeQuests;
            AssignQuestTextToPanels(activeQuests);
        }
        */
    }

    private void OnMouseDown()
    {
        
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

                    switch (quest)
                    {
                        case CollectQuest collectQuest:
                            if (InventoryController.Instance.HasEnoughItems(collectQuest.TargetItem.ID, 
                                collectQuest.RequiredAmount))
                            {
                                InventoryController.Instance.RemoveItem(collectQuest.TargetItem.ID,
                                collectQuest.RequiredAmount);

                                QuestManager.Instance.CompleteQuest();
                            }
                            break;
                    }
                }

                QuestManager.Instance.DeleteActiveQuest();

                for (int i = 0; i < QuestManager.Instance.activeQuests.Count; i++)
                {
                    Debug.Log($"Оставшиеся квесты после выполнения" +
                        $"{i}. {QuestManager.Instance.activeQuests[i].QuestDescription}");
                }
            }

        }        

    }

    /// <summary>
    /// Присваивает описания квестов панелям с описанием квестов.
    /// </summary>
    /// <param name="activeQuests"></param>
    public void AssignQuestTextToPanels(List <QuestBase> activeQuests)
    {
        QuestDescription1.text = activeQuests[0].QuestDescription;
        QuestDescription2.text = activeQuests[1].QuestDescription;
        QuestDescription3.text = activeQuests[2].QuestDescription;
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
        collectQuest = questGenerator.GenerateCollectQuest();

        QuestManager.Instance.AcceptQuest(collectQuest);

        Debug.Log($"Создан квест: {collectQuest.QuestDescription}");

        switch (questNumber)
        {
            case 1:
                QuestTable1.SetActive(false);
                break;
            case 2:
                QuestTable2.SetActive(false);
                break;
            case 3:
                QuestTable3.SetActive(false);
                break;
        }

        for (int i = 0; i < QuestManager.Instance.activeQuests.Count; i++)
        {
            Debug.Log($"{i}. {QuestManager.Instance.activeQuests[i].QuestDescription}");
        }
    }
}
