using UnityEngine;

public class KillQuest : QuestBase
{
    public string EnemyID { get; set; }

    public EnemySO Enemy { get; set; }
    public int RequiredKills { get; set; }

    public int CurrentKills { get; set; }

    public KillQuest()
    {
        QuestName = "Устранение врагов";
    }

    public override bool CheckCompletion()
    {
        if (CurrentKills >= RequiredKills)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

}
