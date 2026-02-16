using UnityEngine;

public class AtomStep
{
    public RuleBasedAtom atom;
    public string targetName;      // "грибы", "волки", "лесная_поляна"
    public int requiredCount;      // 5 грибов, 3 волка
    public int currentCount;       // прогресс
    public string description;     // готовое описание

    // Для COLLECT квеста
    public Item targetItem;

    // Для REACH квеста
    private bool _isReached = false;
    public ReachPoint targetPosition;


    public AtomStep() { }

    public bool IsCompleted = false;

    public void IncrementProgress(int amount = 1)
    {
        currentCount = Mathf.Min(currentCount + amount, requiredCount);
    }

    public bool CheckCompletion()
    {
        if (currentCount >= requiredCount)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public void IsReachedTrue()
    {
        _isReached = true;
    }

    public bool CheckReached()
    {
        return _isReached;
    }

}
