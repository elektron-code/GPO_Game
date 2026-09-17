using UnityEngine;
using VContainer;
using System.Collections.Generic;
using VContainer.Unity;

/// <summary>
/// Размещает объекты в мире на основе настроек спавнеров.
/// </summary>
public class ObjectPlacer : MonoBehaviour
{
    [Inject] private IObjectResolver _container;
    [Inject] private WorldContext _context;
    [Inject] private ISeedProvider _seedProvider;
    [Inject] private INoiseGenerator _noiseGenerator;

    [Header("Object Spawners")]
    [SerializeField] private SpawnerData[] _spawners;

    [Header("Parent Container")]
    [SerializeField] private Transform _objectsParent;
    [SerializeField] private bool _autoCreateParent = true;
    [SerializeField] private string _parentName = "WorldObjects";

    // Словарь для хранения родительских объектов каждого спавнера
    private Dictionary<string, Transform> _spawnerParents = new Dictionary<string, Transform>();
    // Список центров кластеров для проверки расстояния между ними
    private List<Vector2Int> _clusterCenters = new List<Vector2Int>();
    // Словарь стратегий размещения объектов 
    private Dictionary<PlacementMode, IPlacementStrategy> _strategies;

    private System.Random _random;
    private int _seed;

    private void Awake()
    {
        InitializeStrategies();
    }

    /// <summary>
    /// Инициализирует стратегии размещения.
    /// </summary>
    private void InitializeStrategies()
    {
        _strategies = new Dictionary<PlacementMode, IPlacementStrategy>
        {
            { PlacementMode.Random, new RandomPlacementStrategy() },
            { PlacementMode.Noise, new NoisePlacementStrategy(_noiseGenerator) }
        };
    }

    /// <summary>
    /// Получает стратегию для спавнера, инициализируя её при необходимости.
    /// </summary>
    private IPlacementStrategy GetStrategy(SpawnerData spawner)
    {
        if (!_strategies.TryGetValue(spawner.PlacementMode, out var strategy))
        {
            strategy = _strategies[PlacementMode.Random];
        }

        // Инициализируем Noise-стратегию, если она используется
        if (strategy is NoisePlacementStrategy noiseStrategy)
        {
            noiseStrategy.Initialize(spawner, _context.Size, _seed);
        }

        return strategy;
    }

    /// <summary>
    /// Размещает все объекты на основе настроек спавнеров.
    /// </summary>
    public void PlaceAllObjects()
    {
        if (_context == null)
        {
            return;
        }

        _seed = _seedProvider.CurrentSeed;
        _random = new System.Random(_seed);

        CreateParentObject();

        foreach (var spawner in _spawners)
        {
            if (spawner == null || spawner.ObjectsForSpawn == null || spawner.ObjectsForSpawn.Length == 0)
                continue;

            _clusterCenters.Clear();

            Transform spawnerParent = CreateSpawnerParent(spawner);
            PlaceSpawner(spawner, spawnerParent);
        }
        Debug.Log($"[ObjectPlacer] All objects placed with seed: {_seed}");
    }

    // ===== Создание родительских объектов =====

    private void CreateParentObject()
    {
        if (_objectsParent != null) return;

        if (_autoCreateParent)
        {
            GameObject parentGO = new GameObject(_parentName);
            parentGO.transform.SetParent(transform);
            _objectsParent = parentGO.transform;
        }
    }

    private Transform CreateSpawnerParent(SpawnerData spawner)
    {
        if (_spawnerParents.TryGetValue(spawner.SpawnerName, out Transform existing))
            return existing;

        string safeName = CleanName(spawner.SpawnerName);

        GameObject parentGO = new GameObject(safeName);
        parentGO.transform.SetParent(_objectsParent);

        Transform newParent = parentGO.transform;
        _spawnerParents[spawner.SpawnerName] = newParent;

        return newParent;
    }

    private string CleanName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "UnnamedSpawner";

        char[] invalidChars = new char[] { ' ', '/', '\\', ':', '*', '?', '"', '<', '>', '|', '\t', '\n' };
        foreach (char c in invalidChars)
        {
            name = name.Replace(c.ToString(), "_");
        }

        while (name.Contains("__"))
        {
            name = name.Replace("__", "_");
        }

        return name;
    }

    // ===== Размещение объектов =====

    private void PlaceSpawner(SpawnerData spawner, Transform parent)
    {
        if (spawner.UseClustering)
        {
            PlaceClusters(spawner, parent);
        }
        else
        {
            int count = CalculateObjectCount(spawner);
            if (count <= 0) return;

            IPlacementStrategy strategy = GetStrategy(spawner);
            Debug.Log($"[ObjectPlacer] Placing {count} objects for '{spawner.SpawnerName}' using {strategy.GetType().Name}");

            for (int i = 0; i < count; i++)
            {
                TryPlaceObject(spawner, parent, strategy);
            }
        }
    }

    private int CalculateObjectCount(SpawnerData spawner)
    {
        return spawner.SpawnMode switch
        {
            SpawnMode.Fixed => _random.Next(spawner.MinFixedCount, spawner.MaxFixedCount + 1),
            SpawnMode.Density => CalculateDensityCount(spawner),
            _ => 0
        };
    }

    private int CalculateDensityCount(SpawnerData spawner)
    {
        int size = _context.Size;
        float area = size * size;
        int count = Mathf.RoundToInt(area * spawner.DensityPerUnit);
        return Mathf.Clamp(count, spawner.MinCount, spawner.MaxCount);
    }

    // ===== Размещение одного объекта =====

    private void TryPlaceObject(SpawnerData spawner, Transform parent, IPlacementStrategy strategy, Vector2Int? forcedPosition = null)
    {
        if (spawner.ObjectsForSpawn == null || spawner.ObjectsForSpawn.Length == 0)
            return;

        int objIndex = _random.Next(0, spawner.ObjectsForSpawn.Length);
        WorldObjectData objectData = spawner.ObjectsForSpawn[objIndex];

        Vector2Int position = forcedPosition ?? strategy.GetPosition(spawner, objectData, _context, _random);
        if (position.x < 0) return;

        PlaceObject(position, objectData, spawner, parent);
    }

    // ===== Размещение объекта =====

    private void PlaceObject(Vector2Int position, WorldObjectData objectData, SpawnerData spawner = null, Transform parent = null)
    {
        if (objectData.Prefab == null) return;

        Vector3 worldPos = new Vector3(
            position.x + objectData.Size.x / 2f,
            position.y + objectData.Size.y / 2f,
            0
        );

        Transform targetParent = parent ?? _objectsParent;

        GameObject obj = _container.Instantiate(objectData.Prefab, worldPos, Quaternion.identity, targetParent);

        var worldObj = obj.GetComponent<WorldObject>();
        if (worldObj == null)
        {
            worldObj = obj.AddComponent<WorldObject>();
        }

        string fullId = $"{spawner?.SpawnerName}_{objectData.Id}";
        worldObj.ObjectId = fullId;
        worldObj.Position = position;
        worldObj.Size = objectData.Size;

        for (int x = position.x; x < position.x + objectData.Size.x; x++)
        {
            for (int y = position.y; y < position.y + objectData.Size.y; y++)
            {
                _context.MarkOccupied(new Vector2Int(x, y), fullId);
            }
        }

        SetSortingOrder(obj, position.y);
    }

    // ===== Сортировка по Y (для правильной отрисовки: объекты ниже отрисовываются поверх объектов, которые выше) =====

    private void SetSortingOrder(GameObject obj, int yPosition)
    {
        var spriteRenderer = obj.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = -yPosition;
        }

        var childRenderers = obj.GetComponentsInChildren<SpriteRenderer>();
        foreach (var renderer in childRenderers)
        {
            if (renderer != spriteRenderer)
            {
                renderer.sortingOrder = -yPosition;
            }
        }

        var particleSystems = obj.GetComponentsInChildren<ParticleSystemRenderer>();
        foreach (var ps in particleSystems)
        {
            ps.sortingOrder = -yPosition;
        }
    }

    // ===== Кластеризация =====

    private void PlaceClusters(SpawnerData spawner, Transform parent)
    {
        int clusterCount = CalculateClusterCount(spawner);
        if (clusterCount <= 0) return;

        IPlacementStrategy strategy = GetStrategy(spawner);
        Debug.Log($"[ObjectPlacer] Placing {clusterCount} clusters for '{spawner.SpawnerName}' using {strategy.GetType().Name}");

        int maxAttempts = 100;

        for (int i = 0; i < clusterCount; i++)
        {
            bool placed = TryPlaceSingleCluster(spawner, parent, strategy, maxAttempts);
            if (!placed)
            {
                Debug.LogWarning($"[ObjectPlacer] Failed to place cluster {i + 1}/{clusterCount} for '{spawner.SpawnerName}'");
            }
        }
    }

    private bool TryPlaceSingleCluster(SpawnerData spawner, Transform parent, IPlacementStrategy strategy, int maxAttempts)
    {
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector2Int center = strategy.GetClusterCenter(spawner, _context, _random, _clusterCenters);
            if (center.x < 0) continue;

            List<Vector2Int> positions = strategy.GetClusterPositions(spawner, center, _context, _random);

            if (positions.Count >= spawner.ClusterSizeMin)
            {
                foreach (var pos in positions)
                {
                    TryPlaceObject(spawner, parent, strategy, pos);
                }
                return true;
            }
            else
            {
                foreach (var pos in positions)
                {
                    _context.MarkUnoccupied(pos);
                }
            }
        }

        return false;
    }

    private int CalculateClusterCount(SpawnerData spawner)
    {
        if (spawner.SpawnMode == SpawnMode.Fixed)
        {
            return _random.Next(spawner.MinFixedCount, spawner.MaxFixedCount + 1);
        }
        else // Density
        {
            int size = _context.Size;
            float area = size * size;
            int count = Mathf.RoundToInt(area * spawner.DensityPerUnit);
            return Mathf.Clamp(count, spawner.MinCount, spawner.MaxCount);
        }
    }
}