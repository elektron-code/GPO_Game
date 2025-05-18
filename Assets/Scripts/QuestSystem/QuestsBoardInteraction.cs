using UnityEngine;

/// <summary>
/// Обрабатывает взаимодействие с доской квестой.
/// </summary>
public class QuestsBoardInteraction : MonoBehaviour
{
    /// <summary>
    /// Флаг, который показывает, создан ли квест.
    /// </summary>
    private bool _isQuestAccepted = false;

    /// <summary>
    /// Генератор квеста.
    /// </summary>
    public QuestGenerator questGenerator;

    /// <summary>
    /// Контроллер инвентаря.
    /// </summary>
    private InventoryController inventoryController;

    /// <summary>
    /// Квест.
    /// </summary>
    private Quest _quest;

    private void Start()
    {
        inventoryController = FindAnyObjectByType<InventoryController>();
    }

    private void OnMouseDown()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!_isQuestAccepted)
            {
                _quest = questGenerator.GenerateQuest();
                _isQuestAccepted = true;

                Debug.Log(_quest.questDescription + "\n" + _quest.questType + "\n" +
                _quest.questAmount + "\n");
                return;
            }

            if (inventoryController.HasEnoughItems(_quest.questObject.ID, 
                _quest.questAmount))
            {
                if (inventoryController.RemoveItem(_quest.questObject.ID,
                _quest.questAmount))
                {
                    _isQuestAccepted = false;

                    Debug.Log("Квест сдан!");
                }

                else
                {
                    Debug.LogError("Ошибка при удалении ресурсов!");
                }
            }
            else
            {
                Debug.Log("Ресурсов нет");
            }    
        }
    }

}
