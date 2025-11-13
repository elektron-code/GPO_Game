using UnityEngine;

public class QuestListUI : MonoBehaviour
{
    [SerializeField] private Transform questListParent;
    [SerializeField] private GameObject questButtonPrefab;

    private void Start()
    {
        QuestManager.Instance.OnQuestAdded += OnQuestAdded;
    }

    private void OnQuestAdded(QuestBase Quest)
    {
        RefreshQuestList();
    }

    public void RefreshQuestList()
    {
        // Создаем кнопки для активных квестов
        var activeQuests = QuestManager.Instance.activeQuests;
        foreach (var quest in activeQuests)
        {
            if (quest.Status == QuestStatus.Active)
            {
                CreateQuestButton(quest);
            }
        }
    }

    private void CreateQuestButton(QuestBase Quest)
    {
        GameObject buttonObj = Instantiate(questButtonPrefab, questListParent);
    }
}
