using UnityEditor.PackageManager.Requests;
using UnityEngine;

/// <summary>
/// Обрабатывает взаимодействие с доской квестой.
/// </summary>
public class QuestsBoardInteraction : MonoBehaviour
{
    // Ссылка на генератор
    public QuestGenerator questGenerator; 

    private InventoryController inventoryController;

    // Текущий предлагаемый квест
    private CollectQuest currentQuest; 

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
    }

}
