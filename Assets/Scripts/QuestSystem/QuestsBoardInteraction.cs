using UnityEditor.PackageManager.Requests;
using UnityEngine;

/// <summary>
/// Обрабатывает взаимодействие с доской квестой.
/// </summary>
public class QuestsBoardInteraction : MonoBehaviour
{
    public QuestGenerator questGenerator; // Ссылка на генератор
                                          //public GameObject questUI;            // UI панель квестов
                                          //public Text questDescriptionText;     // Текст описания квеста
                                          //public Button acceptButton;           // Кнопка принятия
                                          //public Button turnInButton;           // Кнопка сдачи

    private InventoryController inventoryController;
    private CollectQuest currentQuest; // Текущий предлагаемый квест

    private int currentQestsCount = 0;

    private void Start()
    {
        inventoryController = FindAnyObjectByType<InventoryController>();
    }

    private void OnMouseDown()
    {
        if (Input.GetMouseButtonDown(0))
        {

            if (QuestManager.Instance.IsListEmpty())
            {
                currentQuest = questGenerator.GenerateCollectQuest();
                
                QuestManager.Instance.AcceptQuest(currentQuest);

                Debug.Log($"Принят квест: {currentQuest.questName}, {currentQuest.targetItem.Name}, {currentQuest.requiredAmount}");
            }

            else
            {
                QuestManager.Instance.TurnInQuest();

                if (inventoryController.HasEnoughItems(currentQuest.targetItem.ID, currentQuest.requiredAmount))
                {
                    inventoryController.RemoveItem(currentQuest.targetItem.ID,
                    currentQuest.requiredAmount);

                    QuestManager.Instance.CompleteQuest();
                }
            }
        }
    }

}
