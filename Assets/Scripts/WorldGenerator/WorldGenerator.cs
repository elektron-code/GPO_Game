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
    [SerializeField] private Tilemap[] _tilemaps;

    // Карты
    private float[,] _heightMap;
    private float[,] _moistureMap;
    private float[,] _islandMask;

    // Кэшированные слои (для быстрого доступа по условиям)
    private Dictionary<int, List<LayerData>> _layersByPriority;
    private List<LayerData> _sortedLayers;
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

        // 1. Настройка Seed
        _currentSeed = _config.seed == 0 ? _seedProvider.GenerateSeed() : _config.seed;
        _seedProvider.SetSeed(_currentSeed);
        Debug.Log($"[WorldGenerator] Generating world '{_config.worldName}' with seed: {_currentSeed}");

        // 2. Генерация карт
        GenerateHeightMap();
        GenerateMoistureMap();
        GenerateIslandMask();
        ApplyMaskToMaps();

        // 3. Сортировка слоёв по приоритету (orderInLayer)
        _sortedLayers = new List<LayerData>(_config.layers);
        _sortedLayers.Sort((a, b) => a.orderInLayer.CompareTo(b.orderInLayer));

        // 4. Создание Tilemap для каждого слоя
        CreateTilemaps();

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

    private void CreateTilemaps()
    {
        int layerCount = _sortedLayers.Count;
        if (_tilemaps == null || _tilemaps.Length != layerCount)
        {
            // Найти или создать Grid
            Grid grid = GetComponentInParent<Grid>();
            if (grid == null)
            {
                GameObject gridGO = new GameObject("Grid");
                gridGO.transform.SetParent(transform);
                grid = gridGO.AddComponent<Grid>();
            }

            // Удалить старые дочерние Tilemap (если есть)
            foreach (Transform child in grid.transform)
            {
                if (child.TryGetComponent<Tilemap>(out _))
                {
                    DestroyImmediate(child.gameObject);
                }
            }

            _tilemaps = new Tilemap[layerCount];
            for (int i = 0; i < layerCount; i++)
            {
                LayerData layer = _sortedLayers[i];
                GameObject tilemapGO = new GameObject($"Tilemap_{layer.layerName}");
                tilemapGO.transform.SetParent(grid.transform);
                Tilemap tilemap = tilemapGO.AddComponent<Tilemap>();
                TilemapRenderer renderer = tilemapGO.AddComponent<TilemapRenderer>();
                renderer.sortingOrder = layer.orderInLayer;
                _tilemaps[i] = tilemap;
            }
        }
    }

    private void RenderWorld()
    {
        int size = _config.size;
        int layerCount = _sortedLayers.Count;

        // Очищаем все Tilemap
        foreach (var tilemap in _tilemaps)
        {
            tilemap.ClearAllTiles();
        }

        // 1. Строим карту самого верхнего активного слоя для каждой клетки
        int[,] highestLayerMap = new int[size, size];
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float height = _heightMap[x, y];
                float moisture = _moistureMap[x, y];
                int highestIdx = -1;
                for (int i = 0; i < layerCount; i++)
                {
                    LayerData layer = _sortedLayers[i];
                    if (IsLayerActive(layer, height, moisture))
                    {
                        highestIdx = i;
                    }
                }
                highestLayerMap[x, y] = highestIdx;
            }
        }

        // 2. Отрисовка слоёв (снизу вверх)
        for (int layerIdx = 0; layerIdx < layerCount; layerIdx++)
        {
            LayerData layer = _sortedLayers[layerIdx];
            Tilemap currentTilemap = _tilemaps[layerIdx];
            bool isLastLayer = (layerIdx == layerCount - 1);

            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    // Если текущий слой является верхним для этой клетки
                    if (highestLayerMap[x, y] == layerIdx)
                    {
                        // Ставим тайл в текущую клетку
                        SetTile(currentTilemap, x, y, layer.ruleTile);

                        // Если это не последний слой — расширяем на 2 клетки
                        if (!isLastLayer)
                        {
                            // Проверяем всех соседей в радиусе 2
                            for (int dx = -2; dx <= 2; dx++)
                            {
                                for (int dy = -2; dy <= 2; dy++)
                                {
                                    if (dx == 0 && dy == 0) continue;
                                    int nx = x + dx;
                                    int ny = y + dy;
                                    TryExpandTile(currentTilemap, nx, ny, layer.ruleTile, highestLayerMap, layerIdx, size);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Пытается расширить тайл в соседнюю клетку, если там есть слой с более высоким приоритетом.
    /// </summary>
    private void TryExpandTile(Tilemap tilemap, int x, int y, TileBase tile, int[,] highestLayerMap, int layerIdx, int size)
    {
        if (tile == null) return;
        if (x < 0 || x >= size || y < 0 || y >= size) return;

        // Если в соседней клетке есть слой с индексом > layerIdx (т.е. будет перекрывать)
        if (highestLayerMap[x, y] > layerIdx)
        {
            // Ставим только если там ещё нет тайла (опционально)
            if (tilemap.GetTile(new Vector3Int(x, y, 0)) == null)
            {
                tilemap.SetTile(new Vector3Int(x, y, 0), tile);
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

    private void SetTile(Tilemap tilemap, int x, int y, TileBase tile, int size = -1)
    {
        if (tile == null) return;
        // Проверка границ
        if (size > 0)
        {
            if (x < 0 || x >= size || y < 0 || y >= size) return;
        }
        tilemap.SetTile(new Vector3Int(x, y, 0), tile);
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