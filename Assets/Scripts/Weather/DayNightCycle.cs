using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Смена дня и ночи. Положение «солнца» вычисляется из времени суток,
/// освещение меняется через глобальный Light2D (если он есть на сцене)
/// или через полноэкранное затемнение.
/// </summary>
[DefaultExecutionOrder(-50)]
public class DayNightCycle : MonoBehaviour
{
    [Header("Время")]
    [Tooltip("Длительность полных суток в реальных минутах")]
    [Min(0.1f)] [SerializeField] private float _dayLengthMinutes = 10f;
    [Tooltip("Время суток при старте: 0 — полночь, 0.25 — рассвет, 0.5 — полдень, 0.75 — закат")]
    [Range(0f, 1f)] [SerializeField] private float _startTime = 0.3f;
    [SerializeField] private bool _paused;

    [Header("Солнце")]
    [Tooltip("Насколько растянуты рассвет и закат (0.1 — резко, 0.5 — очень плавно)")]
    [Range(0.05f, 0.6f)] [SerializeField] private float _twilightWidth = 0.25f;

    [Header("Глобальный свет (необязательно)")]
    [Tooltip("Глобальный Light2D. Если пусто — ищется на сцене. Если его нет — используется затемнение экрана")]
    [SerializeField] private Light2D _globalLight;
    [SerializeField] private float _dayIntensity = 1f;
    [SerializeField] private float _nightIntensity = 0.25f;
    [SerializeField] private Color _dayColor = Color.white;
    [SerializeField] private Color _nightColor = new Color(0.4f, 0.5f, 0.85f);
    [SerializeField] private Color _sunsetColor = new Color(1f, 0.6f, 0.4f);

    [Header("Затемнение экрана (если нет Light2D)")]
    [SerializeField] private Color _nightOverlay = new Color(0.02f, 0.03f, 0.12f, 0.6f);
    [Tooltip("Сила оранжевого оттенка на рассвете и закате")]
    [Range(0f, 1f)] [SerializeField] private float _sunsetOverlayAlpha = 0.15f;
    [SerializeField] private int _overlaySortingOrder = -101;

    private UnityEngine.UI.Image _overlay;
    private float _time;
    private bool _wasNight;

    /// <summary>Время суток 0..1 (0 — полночь, 0.5 — полдень).</summary>
    public float TimeOfDay => _time;

    /// <summary>Часы 0..24.</summary>
    public float Hours => _time * 24f;

    /// <summary>Номер текущего дня (с 1).</summary>
    public int Day { get; private set; } = 1;

    /// <summary>Освещённость 0 (ночь) .. 1 (день).</summary>
    public float Daylight { get; private set; }

    /// <summary>Близость к рассвету/закату 0..1.</summary>
    public float Twilight { get; private set; }

    public bool IsNight => Daylight < 0.5f;

    /// <summary>Смена дня на ночь и обратно (true — наступила ночь).</summary>
    public event Action<bool> OnDayPhaseChanged;

    /// <summary>Наступили новые сутки (номер дня).</summary>
    public event Action<int> OnNewDay;

    public bool Paused
    {
        get => _paused;
        set => _paused = value;
    }

    private void Awake()
    {
        _time = _startTime;

        if (_globalLight == null)
        {
            foreach (var light in FindObjectsByType<Light2D>(FindObjectsSortMode.None))
            {
                if (light.lightType == Light2D.LightType.Global)
                {
                    _globalLight = light;
                    break;
                }
            }
        }

        if (_globalLight == null)
        {
            var canvas = ScreenOverlay.CreateCanvas("DayNightOverlay", _overlaySortingOrder);
            canvas.transform.SetParent(transform, false);
            _overlay = ScreenOverlay.CreateImage("Night", canvas.transform);
        }

        UpdateLighting();
        _wasNight = IsNight;
    }

    private void Update()
    {
        if (!_paused)
        {
            _time += Time.deltaTime / (_dayLengthMinutes * 60f);
            if (_time >= 1f)
            {
                _time -= 1f;
                Day++;
                OnNewDay?.Invoke(Day);
            }
        }

        UpdateLighting();

        if (IsNight != _wasNight)
        {
            _wasNight = IsNight;
            OnDayPhaseChanged?.Invoke(IsNight);
        }
    }

    /// <summary>
    /// Устанавливает время суток (0..1).
    /// </summary>
    public void SetTime(float timeOfDay)
    {
        _time = Mathf.Repeat(timeOfDay, 1f);
        UpdateLighting();
    }

    private void UpdateLighting()
    {
        // Высота солнца: -1 в полночь, 1 в полдень
        float sunHeight = -Mathf.Cos(_time * Mathf.PI * 2f);

        Daylight = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-_twilightWidth, _twilightWidth, sunHeight));
        Twilight = 1f - Mathf.Clamp01(Mathf.Abs(sunHeight) / _twilightWidth);

        if (_globalLight != null)
        {
            Color color = Color.Lerp(_nightColor, _dayColor, Daylight);
            _globalLight.color = Color.Lerp(color, _sunsetColor, Twilight * 0.6f);
            _globalLight.intensity = Mathf.Lerp(_nightIntensity, _dayIntensity, Daylight);
        }
        else if (_overlay != null)
        {
            Color color = Color.Lerp(_nightOverlay, _sunsetColor, Twilight * 0.5f);
            color.a = (1f - Daylight) * _nightOverlay.a + Twilight * _sunsetOverlayAlpha;
            _overlay.color = color;
        }
    }

    [ContextMenu("Полдень")]
    private void SetNoon() => SetTime(0.5f);

    [ContextMenu("Полночь")]
    private void SetMidnight() => SetTime(0f);
}
