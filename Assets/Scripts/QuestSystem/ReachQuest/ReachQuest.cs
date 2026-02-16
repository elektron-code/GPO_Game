using UnityEngine;

public class ReachQuest : QuestBase
{
    [Header("Параметры квеста")]
    private bool _isReached = false;
    public string locationName;          // Название локации
    public ReachPoint targetPosition;       // Запасная позиция (если точка не создана)

    public ReachQuest()
    {
        QuestName = "Путушествие";
    }

    public void IsReachedTrue()
    {
        _isReached = true;
    }

    public override bool CheckCompletion()
    {
        return _isReached;
    }
}
