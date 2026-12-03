using UnityEngine;
using UnityEngine.UI;
using VContainer;

/// <summary>
/// Отображает карту мира, созданного WorldGenerator, и позицию игрока на ней.
/// Вешается на страницу карты (MapPage). Если ссылки на RawImage/маркер не заданы,
/// нужные UI-элементы создаются автоматически.
/// </summary>
public class WorldMapView : MonoBehaviour
{
    [Header("UI")]
    [Tooltip("Куда выводится карта. Если пусто — создаётся дочерний RawImage.")]
    [SerializeField] private RawImage _mapImage;
    [Tooltip("Маркер игрока (дочерний к _mapImage). Если пусто — создаётся автоматически.")]
    [SerializeField] private RectTransform _playerMarker;
    [SerializeField] private Sprite _playerMarkerSprite;
    [SerializeField] private Vector2 _playerMarkerSize = new Vector2(14f, 14f);
    [SerializeField] private Color _playerMarkerColor = Color.red;
    [Tooltip("Отступ карты от краёв при автосоздании")]
    [SerializeField] private float _padding = 40f;
    [Tooltip("Показывать карту на весь экран (поверх меню), а не внутри страницы меню. Работает при автосоздании UI")]
    [SerializeField] private bool _fullScreen = true;
    [SerializeField] private Color _backgroundColor = new Color(0.03f, 0.05f, 0.09f, 0.95f);

    [Header("Colors")]
    [Tooltip("Цвет клеток без слоя (обычно — море за пределами острова)")]
    [SerializeField] private Color _emptyColor = new Color(0.05f, 0.25f, 0.55f);
    [Tooltip("Сила отображения рельефа по высоте (0 — плоская карта)")]
    [Range(0f, 0.5f)]
    [SerializeField] private float _heightShading = 0.15f;
    [Tooltip("Цвет клеток с объектами (alpha — сила, 0 — не показывать объекты)")]
    [SerializeField] private Color _objectColor = new Color(0f, 0f, 0f, 0.25f);

    private WorldContext _context;
    private Texture2D _texture;
    private Transform _player;
    private bool _isDirty;
    private GameObject _fullScreenRoot;

    private const int MapTabIndex = 1;

    /// <summary>
    /// Внедряет зависимости во все WorldMapView на сцене, включая неактивные
    /// (страница карты скрыта до открытия). Используется как build callback в LifetimeScope.
    /// </summary>
    public static void InjectAll(IObjectResolver resolver)
    {
        var views = FindObjectsByType<WorldMapView>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        if (views.Length == 0 && resolver.TryResolve(out TabsController tabs)
            && tabs.Pages != null && tabs.Pages.Length > MapTabIndex && tabs.Pages[MapTabIndex] != null)
        {
            views = new[] { tabs.Pages[MapTabIndex].AddComponent<WorldMapView>() };
        }

        foreach (var view in views)
        {
            resolver.Inject(view);
        }
    }

    [Inject]
    public void Construct(WorldContext context)
    {
        if (_context != null)
        {
            _context.OnWorldGenerated -= OnWorldGenerated;
        }

        _context = context;
        _context.OnWorldGenerated += OnWorldGenerated;

        // Мир мог сгенерироваться до внедрения зависимостей
        if (_context.IsInitialized)
        {
            OnWorldGenerated();
        }
    }

    private void Awake()
    {
        PlayerEvents.OnPlayerSpawned += SetPlayer;
    }

    private void OnEnable()
    {
        EnsureUI();
        if (_fullScreenRoot != null) _fullScreenRoot.SetActive(true);

        if (_isDirty)
        {
            Rebuild();
        }

        if (_player == null)
        {
            var player = FindFirstObjectByType<Player>();
            if (player != null) _player = player.transform;
        }

        UpdatePlayerMarker();
    }

    private void OnDisable()
    {
        if (_fullScreenRoot != null) _fullScreenRoot.SetActive(false);
    }

    private void LateUpdate()
    {
        UpdatePlayerMarker();
    }

    private void OnDestroy()
    {
        PlayerEvents.OnPlayerSpawned -= SetPlayer;

        if (_context != null)
        {
            _context.OnWorldGenerated -= OnWorldGenerated;
        }

        if (_texture != null)
        {
            Destroy(_texture);
        }

        if (_fullScreenRoot != null)
        {
            Destroy(_fullScreenRoot);
        }
    }

    private void SetPlayer(Transform player)
    {
        _player = player;
    }

    private void OnWorldGenerated()
    {
        _isDirty = true;

        // Страница карты обычно скрыта — перерисуем при следующем открытии
        if (isActiveAndEnabled)
        {
            Rebuild();
        }
    }

    /// <summary>
    /// Перерисовывает карту по текущим данным мира.
    /// </summary>
    public void Rebuild()
    {
        if (_context == null || !_context.IsInitialized) return;

        EnsureUI();

        _texture = WorldMapTextureBuilder.Build(_context, _emptyColor, _heightShading, _objectColor, _texture);
        _mapImage.texture = _texture;
        _mapImage.enabled = true;
        _isDirty = false;
    }

    private void UpdatePlayerMarker()
    {
        if (_playerMarker == null) return;

        bool visible = _player != null && _context != null && _context.IsInitialized;
        _playerMarker.gameObject.SetActive(visible);
        if (!visible) return;

        // Позиция игрока в клетках -> нормализованные координаты на карте
        Vector2 cell = _context.WorldToCell(_player.position);
        Vector2 normalized = new Vector2(
            Mathf.Clamp01(cell.x / _context.Size),
            Mathf.Clamp01(cell.y / _context.Size));

        _playerMarker.anchorMin = normalized;
        _playerMarker.anchorMax = normalized;
        _playerMarker.anchoredPosition = Vector2.zero;
    }

    /// <summary>
    /// Затемнённая подложка на весь экран — последний дочерний элемент корневого Canvas, рисуется поверх меню.
    /// </summary>
    private GameObject CreateFullScreenBackground(Transform canvasRoot)
    {
        var go = new GameObject("WorldMapFullScreen", typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)go.transform;
        rect.SetParent(canvasRoot, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.SetAsLastSibling();

        var background = go.GetComponent<Image>();
        background.color = _backgroundColor;
        background.raycastTarget = true; // не пропускаем клики в меню под картой
        return go;
    }

    /// <summary>
    /// Создаёт недостающие UI-элементы карты.
    /// </summary>
    private void EnsureUI()
    {
        if (_mapImage == null)
        {
            Transform mapParent = transform;

            if (_fullScreen)
            {
                Canvas canvas = GetComponentInParent<Canvas>();
                if (canvas != null)
                {
                    _fullScreenRoot = CreateFullScreenBackground(canvas.rootCanvas.transform);
                    mapParent = _fullScreenRoot.transform;
                }
            }

            var mapGO = new GameObject("WorldMap", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter));
            var rect = (RectTransform)mapGO.transform;
            rect.SetParent(mapParent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(_padding, _padding);
            rect.offsetMax = new Vector2(-_padding, -_padding);

            var fitter = mapGO.GetComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = 1f;

            _mapImage = mapGO.GetComponent<RawImage>();
            _mapImage.raycastTarget = false;
            _mapImage.enabled = _texture != null;
        }

        if (_playerMarker == null)
        {
            var markerGO = new GameObject("PlayerMarker", typeof(RectTransform), typeof(Image));
            _playerMarker = (RectTransform)markerGO.transform;
            _playerMarker.SetParent(_mapImage.rectTransform, false);
            _playerMarker.sizeDelta = _playerMarkerSize;
            _playerMarker.pivot = new Vector2(0.5f, 0.5f);

            var image = markerGO.GetComponent<Image>();
            image.sprite = _playerMarkerSprite;
            image.color = _playerMarkerColor;
            image.raycastTarget = false;
        }
    }
}
