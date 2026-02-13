using UnityEngine;

public class AtomStep
{
    public RuleBasedAtom atom;
    public string targetName;      // "ãðèáû", "âîëêè", "ëåñíàÿ_ïîëÿíà"
    public int requiredCount;      // 5 ãðèáîâ, 3 âîëêà, 1 ëîêàöèÿ
    public int currentCount;       // ïðîãðåññ
    public string description;     // ãîòîâîå îïèñàíèå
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
