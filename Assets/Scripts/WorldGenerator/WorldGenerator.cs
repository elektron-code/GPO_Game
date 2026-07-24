using UnityEngine;
using UnityEngine.Tilemaps;
using VContainer;
using System.Collections.Generic;

/// <summary>
/// Генератор мира, использующий конфигурацию WorldConfig.
/// </summary>
public class WorldGenerator : MonoBehaviour
{
    [Inject] private ISeedProvider _seedProvider;
    [Inject] private INoiseGenerator _noiseGenerator;
    [Inject] private IIslandMaskProvider _maskProvider;

    [Header("Config")]
    [SerializeField] private WorldConfig _config;

    [Header("Tilemaps")]
    [SerializeField] private Tilemap _tilemap;

    // Карты
    private float[,] _heightMap;
    private float[,] _moistureMap;
    private float[,] _islandMask;

    // Кэшированные слои (для быстрого доступа по условиям)
    private Dictionary<int, List<LayerData>> _layersByPriority;
    private int _currentSeed;

    private void Start()
    {
        GenerateWorld();
    }
    /// <summary>
    /// Запускает генерацию мира.
    /// </summary>
    public void GenerateWorld()
    {
        if (_config == null)
        {
            Debug.LogError("[WorldGenerator] WorldConfig is not assigned!");
            return;
        }

        if (_tilemap == null)
        {
            Debug.LogError("[WorldGenerator] Tilemap is not assigned!");
            return;
        }

        // 1. Настройка Seed
        _currentSeed = _config.seed == 0 ? _seedProvider.GenerateSeed() : _config.seed;
        _seedProvider.SetSeed(_currentSeed);
        Debug.Log($"[WorldGenerator] Generating world '{_config.worldName}' with seed: {_currentSeed}");

        // 2. Генерация карт
        GenerateHeightMap();
        GenerateMoistureMap();
        GenerateIslandMask();

        // 3. Применение маски к картам
        ApplyMaskToMaps();

        // 4. Кэширование слоёв по приоритету
        CacheLayersByPriority();

        // 5. Отрисовка мира
        RenderWorld();

        Debug.Log($"[WorldGenerator] World generation complete! Size: {_config.size}x{_config.size}");
    }

    private void GenerateHeightMap()
    {
        var settings = _config.heightNoise;
        _heightMap = _noiseGenerator.GenerateNoiseMap(
            _config.size,
            _config.size,
            settings.scale,
            _currentSeed,
            settings.octaves,
            settings.persistence,
            settings.lacunarity,
            settings.offset
        );
    }

    private void GenerateMoistureMap()
    {
        var settings = _config.moistureNoise;
        _moistureMap = _noiseGenerator.GenerateNoiseMap(
            _config.size,
            _config.size,
            settings.scale,
            _currentSeed + 1000, // Разный seed для влажности
            settings.octaves,
            settings.persistence,
            settings.lacunarity,
            settings.offset
        );
    }

    private void GenerateIslandMask()
    {
        if (_config.useIslandMask)
        {
            _islandMask = _maskProvider.GenerateMask(
                _config.size,
                _config.falloffPower,
                _config.radiusMultiplier
            );
        }
        else
        {
            // Если маска не нужна, создаём массив из единиц
            _islandMask = new float[_config.size, _config.size];
            for (int x = 0; x < _config.size; x++)
            {
                for (int y = 0; y < _config.size; y++)
                {
                    _islandMask[x, y] = 1f;
                }
            }
        }
    }

    private void ApplyMaskToMaps()
    {
        for (int x = 0; x < _config.size; x++)
        {
            for (int y = 0; y < _config.size; y++)
            {
                _heightMap[x, y] *= _islandMask[x, y];
                _moistureMap[x, y] *= _islandMask[x, y];
            }
        }
    }

    private void CacheLayersByPriority()
    {
        _layersByPriority = new Dictionary<int, List<LayerData>>();

        foreach (var layer in _config.layers)
        {
            if (!_layersByPriority.ContainsKey(layer.orderInLayer))
            {
                _layersByPriority[layer.orderInLayer] = new List<LayerData>();
            }
            _layersByPriority[layer.orderInLayer].Add(layer);
        }
    }

    private void RenderWorld()
    {
        // Очищаем Tilemap
        _tilemap.ClearAllTiles();

        // Сортируем ключи (слои) по приоритету
        var sortedKeys = new List<int>(_layersByPriority.Keys);
        sortedKeys.Sort();

        // Проходим по всем клеткам
        for (int x = 0; x < _config.size; x++)
        {
            for (int y = 0; y < _config.size; y++)
            {
                float height = _heightMap[x, y];
                float moisture = _moistureMap[x, y];

                // Проверяем слои по приоритету
                bool layerPlaced = false;
                foreach (int priority in sortedKeys)
                {
                    foreach (var layer in _layersByPriority[priority])
                    {
                        if (IsLayerActive(layer, height, moisture))
                        {
                            PlaceTile(x, y, layer);
                            layerPlaced = true;
                            break;
                        }
                    }
                    if (layerPlaced) break;
                }

                // Если ни один слой не подошёл, ставим дефолтный
                if (!layerPlaced)
                {
                    // Ставим первый слой из списка (обычно вода или земля)
                    if (_config.layers.Count > 0)
                    {
                        PlaceTile(x, y, _config.layers[0]);
                    }
                }
            }
        }
    }

    private bool IsLayerActive(LayerData layer, float height, float moisture)
    {
        return height >= layer.minHeight &&
               height <= layer.maxHeight &&
               moisture >= layer.minMoisture &&
               moisture <= layer.maxMoisture;
    }

    private void PlaceTile(int x, int y, LayerData layer)
    {
        if (layer.ruleTile == null)
        {
            Debug.LogWarning($"[WorldGenerator] Layer '{layer.layerName}' has no RuleTile assigned!");
            return;
        }

        Vector3Int position = new Vector3Int(x, y, 0);

        // Проверяем, нужно ли использовать случайный спрайт
        if (layer.useRandomSprites && layer.randomSprites != null && layer.randomSprites.Length > 0)
        {
            // Для случайного спрайта нужно использовать специальный подход
            // (можно создать временный Tile или использовать RuleTile с Random Tiling)
            // Пока ставим обычный RuleTile
            _tilemap.SetTile(position, layer.ruleTile);
        }
        else
        {
            _tilemap.SetTile(position, layer.ruleTile);
        }
    }

    // ===== Public методы для управления генерацией =====

    /// <summary>
    /// Перегенерировать мир с новым Seed'ом.
    /// </summary>
    public void RegenerateWithNewSeed()
    {
        _config.seed = 0;
        GenerateWorld();
    }

    /// <summary>
    /// Перегенерировать мир с заданным Seed'ом.
    /// </summary>
    public void RegenerateWithSeed(int seed)
    {
        _config.seed = seed;
        GenerateWorld();
    }

    /// <summary>
    /// Возвращает текущий Seed.
    /// </summary>
    public int GetCurrentSeed()
    {
        return _currentSeed;
    }

    /// <summary>
    /// Возвращает карту высот (для отладки).
    /// </summary>
    public float[,] GetHeightMap()
    {
        return _heightMap;
    }

    // ===== Debug =====

    private void OnDrawGizmos()
    {
        if (_heightMap == null || _config == null) return;

        // Визуализация карты высот (для отладки)
        Gizmos.DrawWireCube(
            new Vector3(_config.size / 2f, _config.size / 2f, 0),
            new Vector3(_config.size, _config.size, 0)
        );
    }
}