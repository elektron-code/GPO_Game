using UnityEngine;

[CreateAssetMenu(fileName = "NewQuest", menuName = "Quest Generation/Quest")]
public class Quest : ScriptableObject
{
    public string questDescription;
    public QuestType questType;
    public int questAmount;
    public Item questObject;
}
