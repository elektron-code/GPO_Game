using System;
using System.Linq;
using UnityEngine;

/// <summary>
/// Повесьте на любой объект с персонажем: игрок подходит и жмёт «взаимодействие» (F), как у сундука.
/// Личность и реплики создаются процедурно, один и тот же персонаж остаётся тем же при каждой генерации мира.
/// </summary>
public class NpcDialogue : MonoBehaviour, IInteractable
{
    [Tooltip("Сид персонажа. 0 — берётся из позиции на карте")]
    [SerializeField] private int _seed;
    [Tooltip("Использовать заданного персонажа вместо сгенерированного")]
    [SerializeField] private bool _useCustomProfile;
    [SerializeField] private NpcProfile _customProfile;
    [Tooltip("Предлагать квесты из QuestGenerator")]
    [SerializeField] private bool _offersQuests = true;
    [SerializeField] private QuestGenerator _questGenerator;
    [SerializeField] private float _interactionRadius = 0.8f;
    [Tooltip("Имя и должность над головой персонажа")]
    [SerializeField] private bool _showNameplate = true;
    [SerializeField] private float _nameplateHeight = 1.5f;

    private static StochasticGrammar _grammar;

    private NpcProfile _profile;
    private DialogueGraph _graph;
    private DialogueRunner _runner;
    private int _conversations;
    private bool _active;

    public NpcProfile Profile => _profile;

    private void Awake()
    {
        _profile = _useCustomProfile && _customProfile != null
            ? _customProfile
            : NpcProfile.Generate(_seed != 0 ? _seed : PositionSeed());

        if (_grammar == null) _grammar = DefaultDialogueGrammar.Create();
        EnsureTrigger();
        if (_showNameplate) CreateNameplate();
    }

    public bool CanInteract() => !_active;

    public void Interact()
    {
        if (!CanInteract()) return;

        _graph = DialogueGenerator.Generate(_profile, DialogueWorld.GetContext(), _grammar, _conversations++, CreateQuest());
        _runner = new DialogueRunner(_graph);
        _runner.NodeChanged += ShowNode;
        _runner.ActionTriggered += OnAction;

        _active = true;
        GameStateController.Instance?.SwitchState(GameState.Interaction);
        _runner.Start();
    }

    public void StopInteract()
    {
        if (!_active) return;

        _active = false;
        DialogueView.Instance.Hide();
        GameStateController.Instance?.SwitchState(GameState.Exploring);
    }

    private void ShowNode(DialogueNode node)
    {
        string[] choices = node.IsEnd
            ? new[] { "Уйти" }
            : node.Choices.Select(choice => choice.Text).ToArray();

        DialogueView.Instance.Show(_profile.Name, node.Line, choices, index =>
        {
            if (node.IsEnd) StopInteract();
            else _runner.Choose(index);
        });
    }

    private void OnAction(DialogueAction action)
    {
        if (action == DialogueAction.AcceptQuest && _graph.Quest != null && QuestManager.Instance != null)
            QuestManager.Instance.AcceptQuest(_graph.Quest);
    }

    private QuestBase CreateQuest()
    {
        if (!_offersQuests) return null;
        if (_questGenerator == null) _questGenerator = FindFirstObjectByType<QuestGenerator>();
        if (_questGenerator == null) return null;

        try
        {
            return _questGenerator.GenerateCollectQuest();
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"[NpcDialogue] Квест не создан, диалог продолжится без него: {exception.Message}");
            return null;
        }
    }

    private void CreateNameplate()
    {
        var plate = new GameObject("Nameplate");
        plate.transform.SetParent(transform, false);
        plate.transform.localPosition = new Vector3(0f, _nameplateHeight, 0f);

        var text = plate.AddComponent<TextMesh>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = _profile.Name + (char)10 + _profile.JobTitle;
        text.fontSize = 64;
        text.characterSize = 0.05f;
        text.anchor = TextAnchor.LowerCenter;
        text.alignment = TextAlignment.Center;
        text.color = Color.white;

        var renderer = plate.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = text.font.material;
        renderer.sortingOrder = 200;
    }

    private int PositionSeed()
    {
        Vector3 position = transform.position;
        return Mathf.RoundToInt(position.x * 31f + position.y * 17f) | 1;
    }

    private void EnsureTrigger()
    {
        if (GetComponentInChildren<Collider2D>() != null) return;

        var trigger = gameObject.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = _interactionRadius;

        int layer = LayerMask.NameToLayer("Interactable");
        if (layer >= 0) gameObject.layer = layer;
    }
}
