using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Окно диалога внизу экрана. Создаётся кодом при первом показе, готовые префабы не нужны.
/// </summary>
public class DialogueView : MonoBehaviour
{
    private const float CharsPerSecond = 70f;
    private const float ButtonHeight = 44f;

    private static readonly Color PanelColor = new Color(0.05f, 0.06f, 0.1f, 0.94f);
    private static readonly Color ButtonColor = new Color(0.16f, 0.2f, 0.3f, 1f);
    private static readonly Color NameColor = new Color(1f, 0.85f, 0.4f, 1f);

    private static DialogueView _instance;

    private GameObject _panel;
    private Text _nameText;
    private Text _lineText;
    private RectTransform _choicesRoot;
    private Font _font;
    private Coroutine _typing;
    private string _fullLine;
    private readonly List<GameObject> _buttons = new List<GameObject>();

    public static DialogueView Instance
    {
        get
        {
            if (_instance == null) _instance = Create();
            return _instance;
        }
    }

    public void Show(string speaker, string line, IReadOnlyList<string> choices, Action<int> onChoice)
    {
        _panel.SetActive(true);
        _nameText.text = speaker;
        _fullLine = line;

        BuildChoices(choices, onChoice);
        _choicesRoot.gameObject.SetActive(false);

        if (_typing != null) StopCoroutine(_typing);
        _typing = StartCoroutine(Type());
    }

    public void Hide()
    {
        if (_typing != null) StopCoroutine(_typing);
        _typing = null;
        _panel.SetActive(false);
    }

    private IEnumerator Type()
    {
        _lineText.text = string.Empty;

        for (float elapsed = 0f; elapsed * CharsPerSecond < _fullLine.Length; elapsed += Time.unscaledDeltaTime)
        {
            _lineText.text = _fullLine.Substring(0, Mathf.Min(_fullLine.Length, (int)(elapsed * CharsPerSecond)));
            yield return null;
        }

        FinishTyping();
    }

    private void FinishTyping()
    {
        if (_typing != null) StopCoroutine(_typing);
        _typing = null;
        _lineText.text = _fullLine;
        _choicesRoot.gameObject.SetActive(true);
    }

    private void BuildChoices(IReadOnlyList<string> choices, Action<int> onChoice)
    {
        foreach (var button in _buttons) Destroy(button);
        _buttons.Clear();

        for (int i = 0; i < choices.Count; i++)
        {
            int index = i;
            GameObject button = CreateButton(choices[i], () => onChoice(index));
            _buttons.Add(button);
        }
    }

    private static DialogueView Create()
    {
        var root = new GameObject("DialogueView", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 60;

        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var view = root.AddComponent<DialogueView>();
        view.Build();
        EnsureEventSystem();
        return view;
    }

    private void Build()
    {
        _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        RectTransform panel = NewRect("Panel", transform, new Vector2(0.1f, 0f), new Vector2(0.9f, 0f), new Vector2(0f, 30f), new Vector2(0f, 490f));
        _panel = panel.gameObject;

        var panelImage = _panel.AddComponent<Image>();
        panelImage.color = PanelColor;
        _panel.AddComponent<Button>().onClick.AddListener(FinishTyping);

        _nameText = NewText("Name", panel, 34, NameColor, FontStyle.Bold,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -56f), new Vector2(-24f, -12f));
        _lineText = NewText("Line", panel, 30, Color.white, FontStyle.Normal,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -170f), new Vector2(-24f, -60f));

        _choicesRoot = NewRect("Choices", panel, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(24f, 16f), new Vector2(-24f, 270f));
        var layout = _choicesRoot.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 6f;
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        _panel.SetActive(false);
    }

    private GameObject CreateButton(string text, UnityAction onClick)
    {
        var buttonObject = new GameObject("Choice", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        buttonObject.transform.SetParent(_choicesRoot, false);
        buttonObject.GetComponent<Image>().color = ButtonColor;
        buttonObject.GetComponent<LayoutElement>().preferredHeight = ButtonHeight;
        buttonObject.GetComponent<Button>().onClick.AddListener(onClick);

        Text label = NewText("Text", (RectTransform)buttonObject.transform, 26, Color.white, FontStyle.Normal,
            Vector2.zero, Vector2.one, new Vector2(16f, 0f), new Vector2(-16f, 0f));
        label.alignment = TextAnchor.MiddleLeft;
        label.text = text;
        return buttonObject;
    }

    private Text NewText(string name, RectTransform parent, int size, Color color, FontStyle style,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        RectTransform rect = NewRect(name, parent, anchorMin, anchorMax, offsetMin, offsetMax);
        var text = rect.gameObject.AddComponent<Text>();
        text.font = _font;
        text.fontSize = size;
        text.fontStyle = style;
        text.color = color;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        return text;
    }

    private static RectTransform NewRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        return rect;
    }

    private static void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;

        var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        eventSystem.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }
}
