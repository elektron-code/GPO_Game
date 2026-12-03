using System.Collections.Generic;

public enum DialogueAction
{
    None,
    AcceptQuest
}

public class DialogueChoice
{
    public string Text;
    public string NextNodeId;
    public DialogueAction Action;
}

public class DialogueNode
{
    public string Id;
    public string Line;
    public List<DialogueChoice> Choices = new List<DialogueChoice>();

    public bool IsEnd => Choices.Count == 0;
}

/// <summary>
/// Готовый разговор: узлы с репликами NPC и вариантами ответа игрока.
/// </summary>
public class DialogueGraph
{
    public string StartId;
    public NpcProfile Npc;
    public QuestBase Quest;
    public Dictionary<string, DialogueNode> Nodes = new Dictionary<string, DialogueNode>();

    public DialogueNode Start => Nodes[StartId];

    public void Add(DialogueNode node) => Nodes[node.Id] = node;
}
