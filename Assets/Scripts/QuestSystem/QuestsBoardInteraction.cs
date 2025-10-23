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
    private InventoryController inventoryController;

    /// <summary>
    /// Текущий предлагаемый квест
    /// </summary>
    private CollectQuest currentQuest;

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
        inventoryController = FindAnyObjectByType<InventoryController>();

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
        /*
        if (Input.GetMouseButtonDown(0))
        {

            if (QuestManager.Instance.IsListEmpty())
            {
                currentQuest = questGenerator.GenerateCollectQuest();
                
                QuestManager.Instance.AcceptQuest(currentQuest);

                Debug.Log($"Принят квест: {currentQuest.QuestDescription}");
            }

            else
            {
                QuestManager.Instance.CompleteQuest();

                if (inventoryController.HasEnoughItems(currentQuest.TargetItem.ID, currentQuest.RequiredAmount))
                {
                    inventoryController.RemoveItem(currentQuest.TargetItem.ID,
                    currentQuest.RequiredAmount);

                    QuestManager.Instance.DeleteActiveQuest();
                }
            }

        }
        */

        if (Input.GetMouseButtonDown(0))
        {
            QuestsBoard.SetActive(true);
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
        currentQuest = questGenerator.GenerateCollectQuest();

        QuestManager.Instance.AcceptQuest(currentQuest);

        Debug.Log($"Создан квест: {currentQuest.QuestDescription}");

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
    }
}
