using System;
using UnityEngine;

/// <summary>
/// Процедурная погода. Влажность, температура и ветер берутся из шума Перлина по seed
/// и плавно меняются со временем; из них вычисляется облачность, дождь, снег, туман и гроза.
/// Ночью холоднее (если на сцене есть DayNightCycle). Визуал — в WeatherRenderer.
/// </summary>
public class WeatherSystem : MonoBehaviour
{
    [Header("Генерация")]
    [Tooltip("Seed погоды (0 — случайный)")]
    [SerializeField] private int _seed = 0;
    [Tooltip("Средняя длительность одной «погоды» в секундах")]
    [Min(1f)] [SerializeField] private float _weatherPeriod = 180f;
    [Tooltip("Время плавного перехода к новому состоянию в секундах")]
    [Min(0.01f)] [SerializeField] private float _smoothing = 5f;

    [Header("Климат")]
    [Tooltip("Смещение влажности: + чаще дожди, - чаще ясно")]
    [Range(-0.5f, 0.5f)] [SerializeField] private float _humidityBias = 0f;
    [Tooltip("Смещение температуры: + теплее, - холоднее (чаще снег)")]
    [Range(-0.5f, 0.5f)] [SerializeField] private float _temperatureBias = 0f;
    [Tooltip("Ниже этой температуры вместо дождя идёт снег")]
    [Range(0f, 1f)] [SerializeField] private float _snowTemperature = 0.25f;
    [Tooltip("Насколько ночью холоднее, чем днём")]
    [Range(0f, 0.5f)] [SerializeField] private float _nightCooling = 0.1f;
    [Tooltip("Если пусто — ищется на сцене")]
    [SerializeField] private DayNightCycle _dayNight;

    [Header("Отладка")]
    [SerializeField] private bool _forceWeather;
    [SerializeField] private WeatherType _forcedType = WeatherType.Rain;

    private Vector2 _humidityOffset, _temperatureOffset, _windOffset;
    private float _time;
    private WeatherState _state;
    private WeatherType _current;
    private WeatherType _candidate;
    private float _candidateTime;

    // Сколько секунд новый тип погоды должен продержаться, чтобы о нём оповестили (защита от мерцания)
    private const float ClassifyDelay = 3f;

    /// <summary>Текущее (сглаженное) состояние погоды.</summary>
    public WeatherState State => _state;

    public WeatherType CurrentWeather => _current;

    /// <summary>Влажность 0..1.</summary>
    public float Humidity { get; private set; }

    /// <summary>Температура 0 (холодно) .. 1 (жарко).</summary>
    public float Temperature { get; private set; }

    public int Seed => _seed;

    /// <summary>Вызывается при смене преобладающего типа погоды.</summary>
    public event Action<WeatherType> OnWeatherChanged;

    private void Awake()
    {
        if (_dayNight == null) _dayNight = FindFirstObjectByType<DayNightCycle>();
        SetSeed(_seed == 0 ? Environment.TickCount : _seed);

        // Сразу выставляем состояние, чтобы игра не начиналась с перехода
        _state = CalculateTargetState();
        _current = _candidate = _state.Classify();
    }

    private void Update()
    {
        _time += Time.deltaTime;

        WeatherState target = CalculateTargetState();
        float t = 1f - Mathf.Exp(-Time.deltaTime / _smoothing);
        _state = WeatherState.Lerp(_state, target, t);

        UpdateWeatherType();
    }

    /// <summary>
    /// Задаёт seed (например, seed мира, чтобы погода была частью генерации).
    /// </summary>
    public void SetSeed(int seed)
    {
        _seed = seed;
        var random = new System.Random(seed);
        _humidityOffset = RandomOffset(random);
        _temperatureOffset = RandomOffset(random);
        _windOffset = RandomOffset(random);
    }

    /// <summary>
    /// Принудительно включает погоду (null — вернуть процедурную).
    /// </summary>
    public void ForceWeather(WeatherType? type)
    {
        _forceWeather = type.HasValue;
        if (type.HasValue) _forcedType = type.Value;
    }

    private WeatherState CalculateTargetState()
    {
        float daylight = _dayNight != null ? _dayNight.Daylight : 1f;
        float x = _time / _weatherPeriod;

        Humidity = Mathf.Clamp01(Fbm(x, _humidityOffset) + _humidityBias);
        Temperature = Mathf.Clamp01(Fbm(x * 0.5f, _temperatureOffset) + _temperatureBias - _nightCooling * (1f - daylight));
        float wind = Mathf.Clamp((Fbm(x * 2f, _windOffset) * 2f - 1f) * 1.5f, -1f, 1f);

        if (_forceWeather) return WeatherState.For(_forcedType);

        float windStrength = Mathf.Abs(wind);
        float precipitation = Smooth(0.55f, 0.72f, Humidity);
        float cold = 1f - Smooth(_snowTemperature - 0.05f, _snowTemperature + 0.05f, Temperature);

        var state = new WeatherState
        {
            Clouds = Smooth(0.4f, 0.6f, Humidity),
            Rain = precipitation * (1f - cold),
            Snow = precipitation * cold,
            Wind = wind
        };

        state.Storm = state.Rain * Smooth(0.45f, 0.8f, windStrength);

        // Туман: влажно, но без осадков и без ветра; чаще ночью и утром
        state.Fog = Smooth(0.45f, 0.55f, Humidity)
                    * (1f - precipitation)
                    * (1f - Smooth(0.2f, 0.5f, windStrength))
                    * Mathf.Lerp(1f, 0.5f, daylight);

        return state;
    }

    private void UpdateWeatherType()
    {
        WeatherType type = _state.Classify();

        if (type != _candidate)
        {
            _candidate = type;
            _candidateTime = 0f;
        }

        if (_candidate == _current) return;

        _candidateTime += Time.deltaTime;
        if (_candidateTime >= ClassifyDelay)
        {
            _current = _candidate;
            OnWeatherChanged?.Invoke(_current);
        }
    }

    /// <summary>
    /// Шум Перлина из двух октав, примерно 0..1.
    /// </summary>
    private static float Fbm(float x, Vector2 offset)
    {
        float n = Mathf.PerlinNoise(offset.x + x, offset.y) * 0.65f
                + Mathf.PerlinNoise(offset.x * 0.5f + x * 3f, offset.y + 17.3f) * 0.35f;

        // Растягиваем: Перлин редко доходит до краёв
        return Mathf.Clamp01((n - 0.5f) * 1.6f + 0.5f);
    }

    private static float Smooth(float from, float to, float value)
    {
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, value));
    }

    private static Vector2 RandomOffset(System.Random random)
    {
        return new Vector2((float)random.NextDouble() * 10000f, (float)random.NextDouble() * 10000f);
    }
}
