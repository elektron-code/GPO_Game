using UnityEngine;

public class QuestsBoardInteraction : MonoBehaviour
{
    private bool _isQuestAccepted = false;

    public QuestGenerator questGenerator;

    private InventoryController inventoryController;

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
                 questGenerator.SpawnQuest();
                _isQuestAccepted = true;
                return;
            }

            if (inventoryController.RemoveItem(questGenerator.Quest.questObject.ID, 
                questGenerator.Quest.questAmount))
            {
                _isQuestAccepted = false;

                Debug.Log(" вест сдан!");
            }

            else
            {
                Debug.Log("–есурсов нет");
            }
        }
    }

}
