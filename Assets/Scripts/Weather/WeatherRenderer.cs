using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Визуал погоды по WeatherSystem.State: дождь и снег (частицы вокруг камеры),
/// затемнение от туч, туман и вспышки молний. Всё, включая текстуру частиц, создаётся из кода.
/// </summary>
public class WeatherRenderer : MonoBehaviour
{
    [Header("Ссылки (если пусто — ищутся автоматически)")]
    [SerializeField] private WeatherSystem _weather;
    [SerializeField] private Camera _camera;
    [Tooltip("Материал частиц. Если пусто — создаётся из встроенного шейдера спрайтов")]
    [SerializeField] private Material _particleMaterial;

    [Header("Дождь")]
    [SerializeField] private float _maxRainRate = 500f;
    [SerializeField] private float _rainFallSpeed = 18f;
    [SerializeField] private float _rainDropSize = 0.06f;
    [SerializeField] private float _rainDropLength = 6f;
    [SerializeField] private Color _rainColor = new Color(0.7f, 0.78f, 0.9f, 0.6f);

    [Header("Снег")]
    [SerializeField] private float _maxSnowRate = 150f;
    [SerializeField] private float _snowFallSpeed = 1.5f;
    [SerializeField] private float _snowFlakeSize = 0.12f;
    [SerializeField] private Color _snowColor = new Color(1f, 1f, 1f, 0.9f);

    [Header("Ветер")]
    [Tooltip("Смещение дождя при максимальном ветре (ед./сек)")]
    [SerializeField] private float _maxWind = 7f;
    [Tooltip("Насколько сильнее ветер сносит снег по сравнению с дождём")]
    [SerializeField] private float _snowWindFactor = 0.4f;

    [Header("Экран")]
    [SerializeField] private Color _cloudShade = new Color(0.06f, 0.08f, 0.16f, 0.45f);
    [SerializeField] private Color _fogColor = new Color(0.78f, 0.8f, 0.83f, 0.55f);
    [Tooltip("Sorting Layer частиц. Если пусто — берётся самый верхний слой, чтобы осадки шли поверх деревьев и объектов")]
    [SerializeField] private string _particleSortingLayer = "";
    [SerializeField] private int _particleSortingOrder = 1000;
    [Tooltip("Порядок Canvas наложения (меньше, чем у игрового UI, чтобы не затемнять интерфейс)")]
    [SerializeField] private int _overlaySortingOrder = -100;

    [Header("Молнии")]
    [SerializeField] private Color _lightningColor = new Color(0.9f, 0.95f, 1f, 0.8f);
    [Tooltip("Интервал между молниями при слабой и сильной грозе, сек")]
    [SerializeField] private Vector2 _lightningInterval = new Vector2(15f, 4f);
    [SerializeField] private float _lightningFadeSpeed = 4f;

    private ParticleSystem _rain;
    private ParticleSystem _snow;
    private Image _shade;
    private Image _fog;
    private Image _flash;
    private Texture2D _particleTexture;

    private float _flashAlpha;
    private float _nextLightningTime;
    private bool _pendingSecondFlash;

    private void Awake()
    {
        if (_weather == null) _weather = GetComponent<WeatherSystem>();
        if (_weather == null) _weather = FindFirstObjectByType<WeatherSystem>();

        CreateParticles();

        var canvas = ScreenOverlay.CreateCanvas("WeatherOverlay", _overlaySortingOrder);
        canvas.transform.SetParent(transform, false);
        _shade = ScreenOverlay.CreateImage("Clouds", canvas.transform);
        _fog = ScreenOverlay.CreateImage("Fog", canvas.transform);
        _flash = ScreenOverlay.CreateImage("Lightning", canvas.transform);
    }

    private void LateUpdate()
    {
        if (_weather == null) return;
        if (_camera == null) _camera = Camera.main;

        WeatherState state = _weather.State;
        float wind = state.Wind * _maxWind;

        // Осадки
        UpdateParticles(_rain, state.Rain * _maxRainRate * (1f + state.Storm), _rainFallSpeed, wind);
        UpdateParticles(_snow, state.Snow * _maxSnowRate, _snowFallSpeed, wind * _snowWindFactor);

        // Тучи и туман
        Color shade = _cloudShade;
        shade.a *= Mathf.Clamp01(state.Clouds * 0.5f + state.Rain * 0.25f + state.Storm * 0.25f);
        _shade.color = shade;

        Color fog = _fogColor;
        fog.a *= state.Fog;
        _fog.color = fog;

        UpdateLightning(state.Storm);
    }

    private void OnDestroy()
    {
        if (_particleTexture != null) Destroy(_particleTexture);
    }

    private void UpdateParticles(ParticleSystem ps, float rate, float fallSpeed, float wind)
    {
        var emission = ps.emission;
        emission.rateOverTime = rate;

        var velocity = ps.velocityOverLifetime;
        velocity.x = new ParticleSystem.MinMaxCurve(wind);
        velocity.y = new ParticleSystem.MinMaxCurve(-fallSpeed);
        velocity.z = new ParticleSystem.MinMaxCurve(0f);

        if (rate > 0.5f && !ps.isEmitting) ps.Play();
        else if (rate <= 0.5f && ps.isEmitting) ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        if (_camera != null) PlaceEmitter(ps, fallSpeed, wind);
    }

    /// <summary>
    /// Держит эмиттер над верхним краем экрана и растягивает его по ширине камеры.
    /// </summary>
    private void PlaceEmitter(ParticleSystem ps, float fallSpeed, float wind)
    {
        float halfHeight = _camera.orthographicSize;
        float halfWidth = halfHeight * _camera.aspect;
        const float margin = 2f;

        // Частица должна пролететь весь экран
        float lifetime = (halfHeight * 2f + margin * 2f) / fallSpeed;
        var main = ps.main;
        main.startLifetime = lifetime;

        // Ветер сносит частицы — сдвигаем эмиттер против ветра и расширяем его
        float drift = wind * lifetime;
        var shape = ps.shape;
        shape.scale = new Vector3(halfWidth * 2f + Mathf.Abs(drift) + margin * 2f, 0.1f, 1f);

        Vector3 camPos = _camera.transform.position;
        ps.transform.position = new Vector3(camPos.x - drift * 0.5f, camPos.y + halfHeight + margin, 0f);
    }

    private void UpdateLightning(float storm)
    {
        if (_flashAlpha > 0f)
        {
            _flashAlpha = Mathf.Max(0f, _flashAlpha - Time.deltaTime * _lightningFadeSpeed);

            // Иногда сразу после первой — вторая, слабее
            if (_pendingSecondFlash && _flashAlpha < 0.3f)
            {
                _pendingSecondFlash = false;
                _flashAlpha = 0.6f;
            }
        }

        if (storm < 0.5f)
        {
            _nextLightningTime = Time.time + Random.Range(1f, _lightningInterval.x * 0.5f);
        }
        else if (Time.time >= _nextLightningTime)
        {
            _flashAlpha = 1f;
            _pendingSecondFlash = Random.value > 0.5f;

            float interval = Mathf.Lerp(_lightningInterval.x, _lightningInterval.y, Mathf.InverseLerp(0.5f, 1f, storm));
            _nextLightningTime = Time.time + Random.Range(interval * 0.5f, interval * 1.5f);
        }

        Color c = _lightningColor;
        c.a *= _flashAlpha;
        _flash.color = c;
    }

    // ===== Создание частиц =====

    private void CreateParticles()
    {
        Material material = _particleMaterial;
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Sprites/Default");

            _particleTexture = CreateSoftDotTexture(32);
            material = new Material(shader) { mainTexture = _particleTexture };
        }

        _rain = CreateParticleSystem("Rain", material, _rainColor, _rainDropSize, 5000, stretched: true);
        _snow = CreateParticleSystem("Snow", material, _snowColor, _snowFlakeSize, 2000, stretched: false);

        // Снежинки слегка «гуляют»
        var noise = _snow.noise;
        noise.enabled = true;
        noise.strength = 0.5f;
        noise.frequency = 0.3f;
    }

    private ParticleSystem CreateParticleSystem(string name, Material material, Color color, float size, int maxParticles, bool stretched)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.playOnAwake = false;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.7f, size * 1.3f);
        main.startColor = color;
        main.maxParticles = maxParticles;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 0f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;

        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = material;
        renderer.sortingLayerID = GetParticleSortingLayerId();
        renderer.sortingOrder = _particleSortingOrder;
        if (stretched)
        {
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = _rainDropLength;
            renderer.velocityScale = 0f;
        }

        return ps;
    }

    private int GetParticleSortingLayerId()
    {
        if (!string.IsNullOrEmpty(_particleSortingLayer))
        {
            int id = SortingLayer.NameToID(_particleSortingLayer);
            if (SortingLayer.IsValid(id)) return id;
        }

        var layers = SortingLayer.layers;
        return layers.Length > 0 ? layers[layers.Length - 1].id : 0;
    }

    /// <summary>
    /// Генерирует мягкую круглую точку — текстуру для капель и снежинок.
    /// </summary>
    private static Texture2D CreateSoftDotTexture(int size)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            name = "WeatherParticle"
        };

        var pixels = new Color32[size * size];
        float radius = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f - radius) / radius;
                float dy = (y + 0.5f - radius) / radius;
                float alpha = Mathf.SmoothStep(1f, 0f, Mathf.Sqrt(dx * dx + dy * dy));
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        return texture;
    }
}
