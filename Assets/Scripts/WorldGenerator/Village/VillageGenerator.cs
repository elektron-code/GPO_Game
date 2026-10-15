using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using VContainer;
using VContainer.Unity;

/// <summary>
/// Генерирует деревни: выбирает ровное место, строит дороги от центральной площади
/// и расставляет вдоль них пресеты зданий. Вызывается из WorldGenerator до ObjectPlacer,
/// поэтому деревья и камни обходят постройки.
/// </summary>
public class VillageGenerator : MonoBehaviour
{
    public const string RoadId = "Village_Road";
    public const string BuildingPrefix = "Village_B_";

    [SerializeField] private VillageConfig _config;
    [SerializeField] private string _parentName = "Villages";

    private WorldContext _context;
    private IObjectResolver _container;
    private System.Random _random;
    private Transform _parent;
    private Tilemap _roadTilemap;
    private readonly List<Vector2Int> _centers = new List<Vector2Int>();

    private static readonly Vector2Int[] Dirs =
        { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    /// <summary>Центры созданных деревень (например, для квестов или спавна игрока).</summary>
    public IReadOnlyList<Vector2Int> VillageCenters => _centers;

    public void Generate(WorldContext context, IObjectResolver container, int seed)
    {
        if (_config == null || context == null || !context.IsInitialized) return;

        _context = context;
        _container = container;
        _random = new System.Random(seed + 7919); // Отдельный поток случайных чисел, чтобы не сдвигать ObjectPlacer
        _centers.Clear();

        CleanupPrevious();
        _parent = new GameObject(_parentName).transform;
        _parent.SetParent(transform);
        CreateRoadTilemap();

        for (int i = 0; i < _config.VillageCount; i++)
        {
            if (!TryFindSite(out Vector2Int center))
            {
                Debug.LogWarning($"[VillageGenerator] Не найдено место для деревни {i + 1}/{_config.VillageCount}");
                break;
            }
            _centers.Add(center);
            BuildVillage(i, center);
        }
    }

    // ===== Подготовка =====

    private void CleanupPrevious()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name == _parentName) Destroy(child.gameObject);
        }
        if (_roadTilemap != null) Destroy(_roadTilemap.gameObject);
        _roadTilemap = null;
    }

    private void CreateRoadTilemap()
    {
        if (_config.RoadTile == null || _context.Grid == null) return;

        var go = new GameObject("Tilemap_VillageRoads");
        go.transform.SetParent(_context.Grid.transform);
        _roadTilemap = go.AddComponent<Tilemap>();

        // Дорога всегда выше самого верхнего слоя земли, что бы ни стояло в конфиге
        int order = _config.RoadSortingOrder;
        if (_context.Layers != null)
        {
            foreach (var layer in _context.Layers)
                order = Mathf.Max(order, layer.OrderInLayer + 1);
        }
        go.AddComponent<TilemapRenderer>().sortingOrder = order;
    }

    // ===== Поиск места =====

    private bool TryFindSite(out Vector2Int center)
    {
        int r = _config.Radius;
        int size = _context.Size;
        center = default;
        if (size < r * 2 + 2) return false;

        float bestScore = 0f;
        bool found = false;

        for (int attempt = 0; attempt < _config.SiteSearchAttempts; attempt++)
        {
            var candidate = new Vector2Int(_random.Next(r, size - r), _random.Next(r, size - r));
            if (!IsFarFromOtherVillages(candidate)) continue;

            float score = EvaluateSite(candidate);
            if (score < _config.MinBuildableFraction) continue;

            if (score > bestScore)
            {
                bestScore = score;
                center = candidate;
                found = true;
                if (score >= 0.99f) break;
            }
        }
        return found;
    }

    private bool IsFarFromOtherVillages(Vector2Int pos)
    {
        foreach (var c in _centers)
            if ((c - pos).sqrMagnitude < _config.MinDistanceBetweenVillages * _config.MinDistanceBetweenVillages)
                return false;
        return true;
    }

    /// <summary>Доля пригодных клеток в круге; 0, если перепад высот слишком велик.</summary>
    private float EvaluateSite(Vector2Int center)
    {
        int r = _config.Radius;
        int total = 0, good = 0;
        float minH = float.MaxValue, maxH = float.MinValue;

        for (int x = -r; x <= r; x += 2)
        {
            for (int y = -r; y <= r; y += 2)
            {
                if (x * x + y * y > r * r) continue;
                var p = center + new Vector2Int(x, y);
                total++;
                if (!IsBuildable(p)) continue;
                good++;
                float h = _context.GetHeight(p);
                minH = Mathf.Min(minH, h);
                maxH = Mathf.Max(maxH, h);
            }
        }
        if (total == 0 || good == 0) return 0f;
        if (maxH - minH > _config.MaxHeightDelta) return 0f;
        return (float)good / total;
    }

    private bool IsBuildable(Vector2Int p)
    {
        if (!_context.IsWithinBounds(p)) return false;
        if (!string.IsNullOrEmpty(_context.PlacedMap[p.x, p.y])) return false;

        int layer = _context.GetLayer(p);
        if (_config.AllowedLayerIndexes == null) return false;
        return Array.IndexOf(_config.AllowedLayerIndexes, layer) >= 0;
    }

    // ===== Построение деревни =====

    private void BuildVillage(int index, Vector2Int center)
    {
        var villageParent = new GameObject($"Village_{index}").transform;
        villageParent.SetParent(_parent);

        // 1. Площадь в центре
        var plazaCells = new HashSet<Vector2Int>();
        if (_config.Plaza != null && _config.Plaza.Prefab != null)
        {
            Vector2Int plazaPos = center - _config.Plaza.Size / 2;
            if (IsAreaFree(plazaPos, _config.Plaza.Size, 0))
            {
                PlaceBuilding(_config.Plaza, plazaPos, villageParent);
                AddRect(plazaCells, plazaPos, _config.Plaza.Size);
            }
        }

        // 2. Дороги
        HashSet<Vector2Int> roads = BuildRoadNetwork(center, plazaCells);
        foreach (var cell in roads)
        {
            _context.MarkOccupied(cell, RoadId);
            if (_roadTilemap != null)
                _roadTilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), _config.RoadTile);
        }

        // 3. Здания
        PlaceBuildings(center, roads, plazaCells, villageParent);

        Debug.Log($"[VillageGenerator] Деревня {index} в {center}: дорог {roads.Count} клеток");
    }

    /// <summary>
    /// Главные дороги крестом от центра + боковые улицы. Дорога обрывается на первой непригодной клетке.
    /// </summary>
    private HashSet<Vector2Int> BuildRoadNetwork(Vector2Int center, HashSet<Vector2Int> plazaCells)
    {
        var roads = new HashSet<Vector2Int>();
        int r = _config.Radius;
        var lanePoints = new List<(Vector2Int origin, Vector2Int dir)>();

        foreach (var dir in Dirs)
        {
            Vector2Int side = new Vector2Int(-dir.y, dir.x); // перпендикуляр
            for (int step = 0; step <= r; step++)
            {
                Vector2Int p = center + dir * step;
                if (!TryAddRoadStripe(roads, plazaCells, p, side)) break;

                if (step > 3 && step % Mathf.Max(2, _config.LaneSpacing) == 0 && step < r - 2)
                {
                    lanePoints.Add((p, side));
                    lanePoints.Add((p, -side));
                }
            }
        }

        foreach (var (origin, dir) in lanePoints)
        {
            if (_random.NextDouble() > _config.LaneChance) continue;
            int length = _random.Next(_config.LaneLengthRange.x, _config.LaneLengthRange.y + 1);
            Vector2Int perp = new Vector2Int(-dir.y, dir.x);

            for (int step = _config.RoadWidth; step < length + _config.RoadWidth; step++)
            {
                Vector2Int p = origin + dir * step;
                if ((p - center).sqrMagnitude > r * r) break;
                if (!TryAddRoadStripe(roads, plazaCells, p, perp)) break;
            }
        }
        return roads;
    }

    /// <summary>Добавляет поперечную полосу дороги шириной RoadWidth. false — дорога упёрлась в препятствие.</summary>
    private bool TryAddRoadStripe(HashSet<Vector2Int> roads, HashSet<Vector2Int> plazaCells, Vector2Int p, Vector2Int across)
    {
        if (plazaCells.Contains(p)) return true; // площадь не преграда: дорога идёт сквозь неё и начинается у её края
        if (!IsBuildable(p)) return false;
        roads.Add(p);
        for (int w = 1; w < _config.RoadWidth; w++)
        {
            Vector2Int q = p + across * ((w + 1) / 2) * (w % 2 == 1 ? 1 : -1);
            if (IsBuildable(q)) roads.Add(q);
        }
        roads.ExceptWith(plazaCells);
        return true;
    }

    // ===== Здания =====

    private void PlaceBuildings(Vector2Int center, HashSet<Vector2Int> roads, HashSet<Vector2Int> plazaCells, Transform parent)
    {
        if (_config.Buildings == null || _config.Buildings.Length == 0) return;

        var distToRoad = BuildDistanceField(roads, plazaCells);
        var counts = new Dictionary<BuildingPreset, int>();
        int target = _random.Next(_config.BuildingCountRange.x, _config.BuildingCountRange.y + 1);
        int placed = 0;

        // Сначала обязательные здания, потом случайное добивание по весам
        foreach (var preset in _config.Buildings)
        {
            if (preset == null || preset.Prefab == null) continue;
            for (int i = 0; i < preset.MinCount; i++)
            {
                if (TryPlaceFromPreset(preset, center, distToRoad, parent)) { Count(counts, preset); placed++; }
            }
        }

        int failures = 0;
        while (placed < target && failures < 10)
        {
            BuildingPreset preset = PickWeighted(counts);
            if (preset == null) break;

            if (TryPlaceFromPreset(preset, center, distToRoad, parent)) { Count(counts, preset); placed++; }
            else { counts[preset] = preset.MaxCount; failures++; } // для этого пресета места не нашлось
        }
    }

    private static void Count(Dictionary<BuildingPreset, int> counts, BuildingPreset p)
    {
        counts.TryGetValue(p, out int c);
        counts[p] = c + 1;
    }

    private BuildingPreset PickWeighted(Dictionary<BuildingPreset, int> counts)
    {
        float total = 0f;
        foreach (var p in _config.Buildings)
            if (IsAvailable(p, counts)) total += p.Weight;
        if (total <= 0f) return null;

        float roll = (float)_random.NextDouble() * total;
        foreach (var p in _config.Buildings)
        {
            if (!IsAvailable(p, counts)) continue;
            roll -= p.Weight;
            if (roll <= 0f) return p;
        }
        return null;
    }

    private static bool IsAvailable(BuildingPreset p, Dictionary<BuildingPreset, int> counts)
    {
        if (p == null || p.Prefab == null || p.Weight <= 0f) return false;
        counts.TryGetValue(p, out int c);
        return c < p.MaxCount;
    }

    /// <summary>Расстояние (в клетках, Чебышёв) от каждой клетки деревни до ближайшей дороги или площади.</summary>
    private Dictionary<Vector2Int, int> BuildDistanceField(HashSet<Vector2Int> roads, HashSet<Vector2Int> plazaCells)
    {
        var dist = new Dictionary<Vector2Int, int>();
        var queue = new Queue<Vector2Int>();
        foreach (var c in roads) { dist[c] = 0; queue.Enqueue(c); }
        foreach (var c in plazaCells) { if (!dist.ContainsKey(c)) { dist[c] = 0; queue.Enqueue(c); } }

        int max = _config.MaxRoadDistance + 1;
        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            int d = dist[cur];
            if (d >= max) continue;
            for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                var n = new Vector2Int(cur.x + dx, cur.y + dy);
                if (dist.ContainsKey(n)) continue;
                dist[n] = d + 1;
                queue.Enqueue(n);
            }
        }
        return dist;
    }

    private bool TryPlaceFromPreset(BuildingPreset preset, Vector2Int center, Dictionary<Vector2Int, int> distToRoad, Transform parent)
    {
        var candidates = new List<(Vector2Int pos, float key)>();
        int r = _config.Radius;

        for (int x = -r; x <= r; x++)
        {
            for (int y = -r; y <= r; y++)
            {
                if (x * x + y * y > r * r) continue;
                Vector2Int pos = center + new Vector2Int(x, y);
                if (!IsNearRoad(pos, preset.Size, distToRoad)) continue;

                float d = new Vector2(x, y).magnitude;
                float jitter = (float)_random.NextDouble() * _config.PlacementJitter;
                float key = preset.Zone switch
                {
                    VillageZone.Center => d + jitter,
                    VillageZone.Outskirts => -d + jitter,
                    _ => jitter * 4f
                };
                candidates.Add((pos, key));
            }
        }

        candidates.Sort((a, b) => a.key.CompareTo(b.key));

        foreach (var (pos, _) in candidates)
        {
            if (!IsAreaFree(pos, preset.Size, _config.BuildingSpacing)) continue;
            if (!FootprintBuildable(pos, preset.Size)) continue;

            PlaceBuilding(preset, pos, parent);
            return true;
        }
        return false;
    }

    /// <summary>Здание должно стоять вдоль дороги: ближайшая клетка футпринта в пределах MaxRoadDistance.</summary>
    private bool IsNearRoad(Vector2Int pos, Vector2Int size, Dictionary<Vector2Int, int> distToRoad)
    {
        int best = int.MaxValue;
        for (int x = pos.x; x < pos.x + size.x; x++)
        for (int y = pos.y; y < pos.y + size.y; y++)
            if (distToRoad.TryGetValue(new Vector2Int(x, y), out int d)) best = Mathf.Min(best, d);

        return best >= 1 && best <= _config.MaxRoadDistance;
    }

    private bool FootprintBuildable(Vector2Int pos, Vector2Int size)
    {
        for (int x = pos.x; x < pos.x + size.x; x++)
        for (int y = pos.y; y < pos.y + size.y; y++)
            if (!IsBuildable(new Vector2Int(x, y))) return false;
        return true;
    }

    /// <summary>Футпринт свободен, а в зазоре вокруг нет других зданий (дороги зазору не мешают).</summary>
    private bool IsAreaFree(Vector2Int pos, Vector2Int size, int padding)
    {
        for (int x = pos.x - padding; x < pos.x + size.x + padding; x++)
        {
            for (int y = pos.y - padding; y < pos.y + size.y + padding; y++)
            {
                var p = new Vector2Int(x, y);
                if (!_context.IsWithinBounds(p)) return false;

                string id = _context.PlacedMap[x, y];
                if (string.IsNullOrEmpty(id)) continue;

                bool inFootprint = x >= pos.x && x < pos.x + size.x && y >= pos.y && y < pos.y + size.y;
                if (inFootprint || id.StartsWith(BuildingPrefix)) return false;
            }
        }
        return true;
    }

    private static void AddRect(HashSet<Vector2Int> set, Vector2Int pos, Vector2Int size)
    {
        for (int x = pos.x; x < pos.x + size.x; x++)
        for (int y = pos.y; y < pos.y + size.y; y++)
            set.Add(new Vector2Int(x, y));
    }

    // ===== Создание объекта =====

    private void PlaceBuilding(BuildingPreset preset, Vector2Int position, Transform parent)
    {
        Vector3 worldPos = new Vector3(position.x + preset.Size.x / 2f, position.y + preset.Size.y / 2f, 0);
        GameObject obj = _container.Instantiate(preset.Prefab, worldPos, Quaternion.identity, parent);

        string fullId = BuildingPrefix + preset.Id;
        var worldObj = obj.GetComponent<WorldObject>();
        if (worldObj == null) worldObj = obj.AddComponent<WorldObject>();
        worldObj.ObjectId = fullId;
        worldObj.Position = position;
        worldObj.Size = preset.Size;

        for (int x = position.x; x < position.x + preset.Size.x; x++)
        for (int y = position.y; y < position.y + preset.Size.y; y++)
            _context.MarkOccupied(new Vector2Int(x, y), fullId);

        // Сортировка по Y — как в ObjectPlacer
        // Здания должны быть в слое объектов, иначе они окажутся под тайлами земли
        bool hasLayer = !string.IsNullOrEmpty(_config.BuildingSortingLayer)
                        && SortingLayer.NameToID(_config.BuildingSortingLayer) != 0;
        foreach (var sr in obj.GetComponentsInChildren<SpriteRenderer>())
        {
            if (hasLayer) sr.sortingLayerName = _config.BuildingSortingLayer;
            sr.sortingOrder = -position.y;
        }
    }
}
