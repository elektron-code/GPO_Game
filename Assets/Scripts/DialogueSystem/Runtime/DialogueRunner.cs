using System;

/// <summary>
/// Проходит по графу диалога: хранит текущий узел, применяет действия выбора и сообщает об изменениях.
/// </summary>
public class DialogueRunner
{
    private readonly DialogueGraph _graph;

    public DialogueNode Current { get; private set; }

    public event Action<DialogueNode> NodeChanged;
    public event Action<DialogueAction> ActionTriggered;

    public DialogueRunner(DialogueGraph graph)
    {
        _graph = graph;
    }

    public void Start() => GoTo(_graph.StartId);

    public void Choose(int index)
    {
        if (Current == null || index < 0 || index >= Current.Choices.Count) return;

        DialogueChoice choice = Current.Choices[index];
        if (choice.Action != DialogueAction.None) ActionTriggered?.Invoke(choice.Action);

        GoTo(choice.NextNodeId);
    }

    private void GoTo(string nodeId)
    {
        Current = _graph.Nodes[nodeId];
        NodeChanged?.Invoke(Current);
    }
}
