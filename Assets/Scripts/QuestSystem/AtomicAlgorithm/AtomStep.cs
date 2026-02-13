using UnityEngine;

public class AtomStep
{
    public RuleBasedAtom atom;
    public string targetName;      // "грибы", "волки", "лесная_поляна"
    public int requiredCount;      // 5 грибов, 3 волка, 1 локация
    public int currentCount;       // прогресс
    public string description;     // готовое описание
    public Item targetItem;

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
}
