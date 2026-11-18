using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using VContainer;
using VContainer.Unity;

/// <summary>
/// Генерирует деревни: выбирает ровное место, строит дороги по случайной планировке
/// (крест, улица, кольцо, сетка), расставляет вдоль них пресеты зданий и соединяет деревни дорогами.
/// Вызывается из WorldGenerator до ObjectPlacer, поэтому деревья и камни обходят постройки.
/// </summary>
public class VillageGenerator : MonoBehaviour
{
    public const string RoadId = "Village_Road";
    public const string BuildingPrefix = "Village_B_";
    public const string FenceId = "Village_Fence";
    public const string DecorId = "Village_Decor";

    [SerializeField] private VillageConfig _config;
    [SerializeField] private string _parentName = "Villages";

    private class VillageInfo
    {
        public Vector2Int Center;
        public int Radius;
        public VillageLayout Layout;
        public HashSet<Vector2Int> Roads;
    }

    private WorldContext _context;
    private IObjectResolver _container;
    private System.Random _random;
    private Transform _parent;
    private Tilemap _roadTilemap;
    private Transform _interiorsRoot;
    private int _enterableInVillage;
    private readonly Dictionary<Sprite, Tile> _tilesetTiles = new Dictionary<Sprite, Tile>();
    private readonly HashSet<Vector2Int> _allRoadCells = new HashSet<Vector2Int>();
    private readonly List<(Vector2Int pos, Vector2Int size)> _placedBuildings = new List<(Vector2Int, Vector2Int)>();
    private readonly List<Vector2Int> _centers = new List<Vector2Int>();
    private readonly List<VillageInfo> _villages = new List<VillageInfo>();
    private readonly Dictionary<BuildingPreset, float> _weightMultiplier = new Dictionary<BuildingPreset, float>();

    private static readonly Vector2Int[] Dirs =
        { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    public IReadOnlyList<Vector2Int> VillageCenters => _centers;

    /// <summary>
    /// Строит деревни по сиду мира: ищет места, рисует дороги, забор, дома и декор, затем соединяет деревни. Вызывается из WorldGenerator до ObjectPlacer.
    /// </summary>
    public void Generate(WorldContext context, IObjectResolver container, int seed)
    {
        if (_config == null || context == null || !context.IsInitialized) return;

        _context = context;
        _container = container;
        _random = new System.Random(seed + 7919);
        _centers.Clear();
        _villages.Clear();
        _allRoadCells.Clear();
        HouseInterior.ResetSlots();

        CleanupPrevious();
        _parent = new GameObject(_parentName).transform;
        _parent.SetParent(transform);
        _interiorsRoot = new GameObject("Interiors").transform;
        _interiorsRoot.SetParent(_parent);
        CreateRoadTilemap();

        for (int i = 0; i < _config.VillageCount; i++)
        {
            int radius = Mathf.Max(8, _config.Radius + _random.Next(-_config.RadiusVariation, _config.RadiusVariation + 1));

            if (!TryFindSite(radius, out Vector2Int center))
            {
                Debug.LogWarning($"[VillageGenerator] Не найдено место для деревни {i + 1}/{_config.VillageCount}");
                break;
            }

            _centers.Add(center);
            _villages.Add(BuildVillage(i, center, radius, PickLayout()));
        }

        if (_config.ConnectVillages) ConnectVillages();

        RenderRoads();
    }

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

    /// <summary>
    /// Создаёт тайлмап дорог выше самого верхнего слоя земли, что бы ни стояло в RoadSortingOrder.
    /// </summary>
    private void CreateRoadTilemap()
    {
        if (_context.Grid == null) return;
        bool hasRoadArt = (_config.Tileset != null && _config.Tileset.HasRoads) || _config.UseProceduralArt || _config.RoadTile != null;
        if (!hasRoadArt) return;

        var go = new GameObject("Tilemap_VillageRoads");
        go.transform.SetParent(_context.Grid.transform);
        _roadTilemap = go.AddComponent<Tilemap>();

        int order = _config.RoadSortingOrder;
        if (_context.Layers != null)
        {
            foreach (var layer in _context.Layers)
                order = Mathf.Max(order, layer.OrderInLayer + 1);
        }
        go.AddComponent<TilemapRenderer>().sortingOrder = order;
    }

    private VillageLayout PickLayout()
    {
        if (_config.AllowedLayouts != null && _config.AllowedLayouts.Length > 0)
            return _config.AllowedLayouts[_random.Next(_config.AllowedLayouts.Length)];

        var all = (VillageLayout[])Enum.GetValues(typeof(VillageLayout));
        return all[_random.Next(all.Length)];
    }

    /// <summary>
    /// Ищет ровное место для деревни среди случайных точек и выбирает лучшее по доле пригодных клеток.
    /// </summary>
    private bool TryFindSite(int r, out Vector2Int center)
    {
        int size = _context.Size;
        center = default;
        if (size < r * 2 + 2) return false;

        float bestScore = 0f;
        bool found = false;

        for (int attempt = 0; attempt < _config.SiteSearchAttempts; attempt++)
        {
            var candidate = new Vector2Int(_random.Next(r, size - r), _random.Next(r, size - r));
            if (!IsFarFromOtherVillages(candidate)) continue;

            float score = EvaluateSite(candidate, r);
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

    private float EvaluateSite(Vector2Int center, int r)
    {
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

    private bool IsLayerAllowed(Vector2Int p)
    {
        if (_config.AllowedLayerIndexes == null) return false;
        return Array.IndexOf(_config.AllowedLayerIndexes, _context.GetLayer(p)) >= 0;
    }

    private bool IsBuildable(Vector2Int p)
    {
        if (!_context.IsWithinBounds(p)) return false;
        if (!string.IsNullOrEmpty(_context.PlacedMap[p.x, p.y])) return false;
        return IsLayerAllowed(p);
    }

    /// <summary>
    /// Строит одну деревню. Порядок важен: дороги и забор резервируют клетки до расстановки домов.
    /// </summary>
    private VillageInfo BuildVillage(int index, Vector2Int center, int radius, VillageLayout layout)
    {
        var villageParent = new GameObject($"Village_{index}_{layout}").transform;
        villageParent.SetParent(_parent);

        _placedBuildings.Clear();
        _enterableInVillage = 0;

        var plazaCells = new HashSet<Vector2Int>();
        if (_config.Plaza != null && _config.Plaza.IsPlaceable)
        {
            Vector2Int plazaSize = _config.Plaza.Visual == BuildingVisual.Procedural ? new Vector2Int(2, 2) : _config.Plaza.Size;
            Vector2Int plazaPos = center - plazaSize / 2;
            if (IsAreaFree(plazaPos, plazaSize, 0))
            {
                PlaceBuilding(_config.Plaza, plazaPos, plazaSize, villageParent, isPlaza: true);
                AddRect(plazaCells, plazaPos, plazaSize);
            }
        }

        HashSet<Vector2Int> roads = BuildRoadNetwork(center, radius, layout, plazaCells);
        roads = KeepConnectedToCenter(roads, plazaCells, center);
        foreach (var cell in roads) CommitRoadCell(cell);

        BuildFence(center, radius, roads, villageParent);

        RollWeightMultipliers();
        PlaceBuildings(center, radius, roads, plazaCells, villageParent);
        PlaceDecor(center, radius, roads, villageParent);

        Debug.Log($"[VillageGenerator] Деревня {index} ({layout}, радиус {radius}) в {center}: дорог {roads.Count} клеток");
        return new VillageInfo { Center = center, Radius = radius, Layout = layout, Roads = roads };
    }

    /// <summary>
    /// Резервирует клетку под дорогу; рисуется она позже, в RenderRoads, когда известны все соседи.
    /// </summary>
    private void CommitRoadCell(Vector2Int cell)
    {
        if (string.IsNullOrEmpty(_context.PlacedMap[cell.x, cell.y]))
            _context.MarkOccupied(cell, RoadId);

        _allRoadCells.Add(cell);
    }

    /// <summary>
    /// Рисует дороги после того, как построены все деревни и связи между ними: тайл зависит от соседей
    /// (край, угол, перекрёсток), а соседей становится известно только в конце.
    /// </summary>
    private void RenderRoads()
    {
        if (_roadTilemap == null) return;

        bool tileset = _config.Tileset != null && _config.Tileset.HasRoads;

        foreach (var cell in _allRoadCells)
        {
            TileBase tile;
            if (tileset) tile = TilesetRoadTile(cell);
            else if (_config.UseProceduralArt) tile = VillageArt.GetRoadTile(RoadMask(cell));
            else tile = _config.RoadTile;

            _roadTilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), tile);
        }
    }

    private TileBase TilesetRoadTile(Vector2Int cell)
    {
        Sprite sprite = _config.Tileset.GetRoad(
            _allRoadCells.Contains(cell + Vector2Int.up),
            _allRoadCells.Contains(cell + Vector2Int.right),
            _allRoadCells.Contains(cell + Vector2Int.down),
            _allRoadCells.Contains(cell + Vector2Int.left));

        if (!_tilesetTiles.TryGetValue(sprite, out Tile tile) || tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sprite;
            tile.colliderType = Tile.ColliderType.None;
            _tilesetTiles[sprite] = tile;
        }
        return tile;
    }

    /// <summary>
    /// Битовая маска соседних клеток дороги — по ней выбирается тайл края или угла.
    /// </summary>
    private int RoadMask(Vector2Int c)
    {
        int mask = 0;
        if (_allRoadCells.Contains(c + new Vector2Int(0, 1))) mask |= VillageArt.N;
        if (_allRoadCells.Contains(c + new Vector2Int(1, 1))) mask |= VillageArt.NE;
        if (_allRoadCells.Contains(c + new Vector2Int(1, 0))) mask |= VillageArt.E;
        if (_allRoadCells.Contains(c + new Vector2Int(1, -1))) mask |= VillageArt.SE;
        if (_allRoadCells.Contains(c + new Vector2Int(0, -1))) mask |= VillageArt.S;
        if (_allRoadCells.Contains(c + new Vector2Int(-1, -1))) mask |= VillageArt.SW;
        if (_allRoadCells.Contains(c + new Vector2Int(-1, 0))) mask |= VillageArt.W;
        if (_allRoadCells.Contains(c + new Vector2Int(-1, 1))) mask |= VillageArt.NW;
        return VillageArt.NormalizeRoadMask(mask);
    }

    /// <summary>
    /// Строит дороги выбранной планировки. Главные дороги доходят до забора, чтобы на них были ворота.
    /// </summary>
    private HashSet<Vector2Int> BuildRoadNetwork(Vector2Int center, int r, VillageLayout layout, HashSet<Vector2Int> plaza)
    {
        var roads = new HashSet<Vector2Int>();

        int reach = r + (_config.BuildFence ? _config.FenceMargin : 0);

        switch (layout)
        {
            case VillageLayout.Street:
                BuildStreet(roads, plaza, center, r, reach);
                break;
            case VillageLayout.Ring:
                BuildRing(roads, plaza, center, r, reach);
                break;
            case VillageLayout.Grid:
                BuildGrid(roads, plaza, center, r, reach);
                break;
            default:
                BuildCross(roads, plaza, center, r, reach);
                break;
        }
        return roads;
    }

    /// <summary>
    /// Крест из двух главных дорог и боковые улицы.
    /// </summary>
    private void BuildCross(HashSet<Vector2Int> roads, HashSet<Vector2Int> plaza, Vector2Int center, int r, int reach)
    {
        var lanes = new List<(Vector2Int origin, Vector2Int dir)>();
        AddSpokes(roads, plaza, center, Dirs, reach, lanes);
        AddLanes(roads, plaza, center, r, lanes, _config.LaneChance);
    }

    /// <summary>
    /// Одна длинная улица (горизонтальная или вертикальная) с боковыми проулками.
    /// </summary>
    private void BuildStreet(HashSet<Vector2Int> roads, HashSet<Vector2Int> plaza, Vector2Int center, int r, int reach)
    {
        Vector2Int[] axis = _random.Next(2) == 0
            ? new[] { Vector2Int.left, Vector2Int.right }
            : new[] { Vector2Int.up, Vector2Int.down };

        var lanes = new List<(Vector2Int origin, Vector2Int dir)>();
        AddSpokes(roads, plaza, center, axis, reach, lanes);
        AddLanes(roads, plaza, center, r, lanes, Mathf.Min(1f, _config.LaneChance + 0.2f));
    }

    /// <summary>
    /// Квадратное кольцо вокруг центра и лучи от площади.
    /// </summary>
    private void BuildRing(HashSet<Vector2Int> roads, HashSet<Vector2Int> plaza, Vector2Int center, int r, int reach)
    {
        int rr = Mathf.Max(5, Mathf.RoundToInt(r * 0.6f));
        var a = center + new Vector2Int(-rr, -rr);
        var b = center + new Vector2Int(rr, -rr);
        var c = center + new Vector2Int(rr, rr);
        var d = center + new Vector2Int(-rr, rr);

        AddLine(roads, plaza, a, b);
        AddLine(roads, plaza, b, c);
        AddLine(roads, plaza, c, d);
        AddLine(roads, plaza, d, a);

        AddSpokes(roads, plaza, center, Dirs, reach, null);
    }

    /// <summary>
    /// Сетка кварталов: две горизонтальные и две вертикальные улицы.
    /// </summary>
    private void BuildGrid(HashSet<Vector2Int> roads, HashSet<Vector2Int> plaza, Vector2Int center, int r, int reach)
    {
        int g = Mathf.Max(4, r / 3);
        int len = Mathf.RoundToInt(r * 0.85f);

        foreach (int offset in new[] { -g, g })
        {
            AddLine(roads, plaza, center + new Vector2Int(-len, offset), center + new Vector2Int(len, offset));
            AddLine(roads, plaza, center + new Vector2Int(offset, -len), center + new Vector2Int(offset, len));
        }

        AddSpokes(roads, plaza, center, Dirs, reach, null);
    }

    /// <summary>
    /// Дороги от центра в заданных направлениях. Если lanes не null, в него добавляются точки для боковых улиц.
    /// </summary>
    private void AddSpokes(HashSet<Vector2Int> roads, HashSet<Vector2Int> plaza, Vector2Int center,
        Vector2Int[] dirs, int length, List<(Vector2Int origin, Vector2Int dir)> lanes)
    {
        foreach (var dir in dirs)
        {
            Vector2Int side = new Vector2Int(-dir.y, dir.x);
            for (int step = 0; step <= length; step++)
            {
                Vector2Int p = center + dir * step;
                if (!TryAddRoadStripe(roads, plaza, p, side)) break;

                if (lanes != null && step > 3 && step % Mathf.Max(2, _config.LaneSpacing) == 0 && step < length - 2)
                {
                    lanes.Add((p, side));
                    lanes.Add((p, -side));
                }
            }
        }
    }

    /// <summary>
    /// Боковые улицы от главных дорог случайной длины в пределах радиуса деревни.
    /// </summary>
    private void AddLanes(HashSet<Vector2Int> roads, HashSet<Vector2Int> plaza, Vector2Int center, int r,
        List<(Vector2Int origin, Vector2Int dir)> lanes, float chance)
    {
        foreach (var (origin, dir) in lanes)
        {
            if (_random.NextDouble() > chance) continue;
            int length = _random.Next(_config.LaneLengthRange.x, _config.LaneLengthRange.y + 1);
            Vector2Int perp = new Vector2Int(-dir.y, dir.x);

            for (int step = _config.RoadWidth; step < length + _config.RoadWidth; step++)
            {
                Vector2Int p = origin + dir * step;
                if ((p - center).sqrMagnitude > r * r) break;
                if (!TryAddRoadStripe(roads, plaza, p, perp)) break;
            }
        }
    }

    /// <summary>
    /// Прямая дорога вдоль оси. Обрывается на первой непригодной клетке.
    /// </summary>
    private void AddLine(HashSet<Vector2Int> roads, HashSet<Vector2Int> plaza, Vector2Int from, Vector2Int to)
    {
        Vector2Int delta = to - from;
        Vector2Int dir = new Vector2Int(Math.Sign(delta.x), Math.Sign(delta.y));
        if (dir == Vector2Int.zero) return;

        Vector2Int side = new Vector2Int(-dir.y, dir.x);
        int steps = Mathf.Max(Mathf.Abs(delta.x), Mathf.Abs(delta.y));

        for (int step = 0; step <= steps; step++)
        {
            if (!TryAddRoadStripe(roads, plaza, from + dir * step, side)) break;
        }
    }

    /// <summary>
    /// Добавляет поперечную полосу дороги шириной RoadWidth. false — дорога упёрлась в препятствие; площадь препятствием не считается.
    /// </summary>
    private bool TryAddRoadStripe(HashSet<Vector2Int> roads, HashSet<Vector2Int> plazaCells, Vector2Int p, Vector2Int across)
    {
        if (plazaCells.Contains(p)) return true;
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

    /// <summary>
    /// Оставляет только дороги, связанные с центром: обрывки, отрезанные водой или препятствием, убираются —
    /// иначе остаются дороги в никуда.
    /// </summary>
    private HashSet<Vector2Int> KeepConnectedToCenter(HashSet<Vector2Int> roads, HashSet<Vector2Int> plaza, Vector2Int center)
    {
        if (roads.Count == 0) return roads;

        var seeds = new List<Vector2Int>();
        foreach (var cell in roads)
        {
            if (cell == center || TouchesSet(cell, plaza)) seeds.Add(cell);
        }
        if (seeds.Count == 0) seeds.Add(NearestCell(roads, center));

        var result = new HashSet<Vector2Int>(seeds);
        var queue = new Queue<Vector2Int>(seeds);
        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                var n = new Vector2Int(cur.x + dx, cur.y + dy);
                if (roads.Contains(n) && result.Add(n)) queue.Enqueue(n);
            }
        }
        return result;
    }

    private static bool TouchesSet(Vector2Int cell, HashSet<Vector2Int> set)
    {
        if (set.Count == 0) return false;
        for (int dx = -1; dx <= 1; dx++)
        for (int dy = -1; dy <= 1; dy++)
            if (set.Contains(new Vector2Int(cell.x + dx, cell.y + dy))) return true;
        return false;
    }

    private static Vector2Int NearestCell(HashSet<Vector2Int> cells, Vector2Int target)
    {
        Vector2Int best = default;
        float bestDist = float.MaxValue;
        foreach (var c in cells)
        {
            float d = (c - target).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = c; }
        }
        return best;
    }

    /// <summary>
    /// Соединяет деревни по минимальному остовному дереву: каждая следующая подключается к ближайшей уже подключённой.
    /// </summary>
    private void ConnectVillages()
    {
        if (_villages.Count < 2) return;

        var connected = new List<VillageInfo> { _villages[0] };
        var remaining = new List<VillageInfo>(_villages);
        remaining.RemoveAt(0);

        while (remaining.Count > 0)
        {
            VillageInfo next = null;
            float best = float.MaxValue;
            foreach (var r in remaining)
            foreach (var c in connected)
            {
                float d = (r.Center - c.Center).sqrMagnitude;
                if (d < best) { best = d; next = r; }
            }

            var candidates = new List<VillageInfo>(connected);
            candidates.Sort((x, y) => (x.Center - next.Center).sqrMagnitude.CompareTo((y.Center - next.Center).sqrMagnitude));

            bool linked = false;
            foreach (var target in candidates)
            {
                if (TryConnect(target, next)) { linked = true; break; }
            }

            if (!linked)
                Debug.LogWarning($"[VillageGenerator] Деревню {next.Center} не удалось соединить дорогой (мешает вода или препятствия)");

            remaining.Remove(next);
            connected.Add(next);
        }
    }

    /// <summary>
    /// Прокладывает дорогу между ближайшими дорожными клетками двух деревень. false, если пути нет.
    /// </summary>
    private bool TryConnect(VillageInfo from, VillageInfo to)
    {
        Vector2Int start = from.Roads.Count > 0 ? NearestCell(from.Roads, to.Center) : from.Center;
        Vector2Int goal = to.Roads.Count > 0 ? NearestCell(to.Roads, from.Center) : to.Center;

        List<Vector2Int> path = FindPath(start, goal);
        if (path == null) return false;

        int width = _config.RoadWidth;
        foreach (var cell in path)
        {
            for (int dx = 0; dx < width; dx++)
            for (int dy = 0; dy < width; dy++)
            {
                var p = new Vector2Int(cell.x + dx, cell.y + dy);
                if (IsRoadPassable(p)) CommitRoadCell(p);
            }
        }
        return true;
    }

    private bool IsRoadPassable(Vector2Int p)
    {
        if (!_context.IsWithinBounds(p)) return false;
        string id = _context.PlacedMap[p.x, p.y];
        if (!string.IsNullOrEmpty(id) && id != RoadId) return false;
        return IsLayerAllowed(p);
    }

    /// <summary>
    /// A* по клеткам. Существующие дороги дешевле (путь жмётся к ним), повороты штрафуются (дорога получается прямее).
    /// Поиск ограничен прямоугольником вокруг начала и конца. null — пути нет.
    /// </summary>
    private List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
    {
        const int pad = 30;
        const float emptyCost = 1f;
        const float roadCost = 0.3f;
        const int noDir = 4;

        int minX = Mathf.Max(0, Mathf.Min(start.x, goal.x) - pad);
        int maxX = Mathf.Min(_context.Size - 1, Mathf.Max(start.x, goal.x) + pad);
        int minY = Mathf.Max(0, Mathf.Min(start.y, goal.y) - pad);
        int maxY = Mathf.Min(_context.Size - 1, Mathf.Max(start.y, goal.y) + pad);
        int w = maxX - minX + 1;
        int h = maxY - minY + 1;

        int StateIndex(int x, int y, int dir) => ((y - minY) * w + (x - minX)) * 5 + dir;

        var g = new float[w * h * 5];
        var parent = new int[w * h * 5];
        var closed = new bool[w * h * 5];
        for (int i = 0; i < g.Length; i++) { g[i] = float.MaxValue; parent[i] = -1; }

        float Heuristic(int x, int y) => (Mathf.Abs(x - goal.x) + Mathf.Abs(y - goal.y)) * roadCost;

        var open = new SortedSet<(float f, int state)>();
        int startState = StateIndex(start.x, start.y, noDir);
        g[startState] = 0f;
        open.Add((Heuristic(start.x, start.y), startState));

        while (open.Count > 0)
        {
            var top = open.Min;
            open.Remove(top);
            int state = top.state;
            if (closed[state]) continue;
            closed[state] = true;

            int dir = state % 5;
            int cellIndex = state / 5;
            int x = cellIndex % w + minX;
            int y = cellIndex / w + minY;

            if (x == goal.x && y == goal.y)
            {
                var path = new List<Vector2Int>();
                for (int s = state; s != -1; s = parent[s])
                {
                    int ci = s / 5;
                    path.Add(new Vector2Int(ci % w + minX, ci / w + minY));
                }
                path.Reverse();
                return path;
            }

            for (int d = 0; d < 4; d++)
            {
                int nx = x + Dirs[d].x;
                int ny = y + Dirs[d].y;
                if (nx < minX || nx > maxX || ny < minY || ny > maxY) continue;

                var n = new Vector2Int(nx, ny);
                bool isGoal = nx == goal.x && ny == goal.y;
                if (!isGoal && !IsRoadPassable(n)) continue;

                bool onRoad = _context.PlacedMap[nx, ny] == RoadId;
                float cost = onRoad ? roadCost : emptyCost;
                if (dir != noDir && dir != d) cost += _config.RoadTurnPenalty;

                int ns = StateIndex(nx, ny, d);
                float ng = g[state] + cost;
                if (ng >= g[ns]) continue;

                g[ns] = ng;
                parent[ns] = state;
                open.Add((ng + Heuristic(nx, ny), ns));
            }
        }
        return null;
    }

    /// <summary>
    /// Меняет веса пресетов для текущей деревни, из-за чего состав зданий в деревнях разный.
    /// </summary>
    private void RollWeightMultipliers()
    {
        _weightMultiplier.Clear();
        if (_config.Buildings == null) return;

        foreach (var preset in _config.Buildings)
        {
            if (preset == null) continue;
            float roll = Mathf.Lerp(0.2f, 1.8f, (float)_random.NextDouble());
            _weightMultiplier[preset] = Mathf.Lerp(1f, roll, _config.BuildingMixVariation);
        }
    }

    /// <summary>
    /// Расставляет здания: сначала обязательные (MinCount), затем по весам до нужного числа, которое растёт с площадью деревни.
    /// </summary>
    private void PlaceBuildings(Vector2Int center, int radius, HashSet<Vector2Int> roads, HashSet<Vector2Int> plazaCells, Transform parent)
    {
        if (_config.Buildings == null || _config.Buildings.Length == 0) return;

        var distToRoad = BuildDistanceField(roads, plazaCells);
        var counts = new Dictionary<BuildingPreset, int>();

        float areaScale = Mathf.Clamp((float)(radius * radius) / (_config.Radius * _config.Radius), 0.5f, 2f);
        int target = Mathf.RoundToInt(_random.Next(_config.BuildingCountRange.x, _config.BuildingCountRange.y + 1) * areaScale);
        int placed = 0;

        foreach (var preset in _config.Buildings)
        {
            if (preset == null || !preset.IsPlaceable) continue;
            for (int i = 0; i < preset.MinCount; i++)
            {
                if (TryPlaceFromPreset(preset, center, radius, distToRoad, parent)) { Count(counts, preset); placed++; }
            }
        }

        int failures = 0;
        while (placed < target && failures < 10)
        {
            BuildingPreset preset = PickWeighted(counts);
            if (preset == null) break;

            if (TryPlaceFromPreset(preset, center, radius, distToRoad, parent)) { Count(counts, preset); placed++; }
            else { counts[preset] = preset.MaxCount; failures++; }
        }
    }

    private static void Count(Dictionary<BuildingPreset, int> counts, BuildingPreset p)
    {
        counts.TryGetValue(p, out int c);
        counts[p] = c + 1;
    }

    private float WeightOf(BuildingPreset p)
    {
        return _weightMultiplier.TryGetValue(p, out float m) ? p.Weight * m : p.Weight;
    }

    private BuildingPreset PickWeighted(Dictionary<BuildingPreset, int> counts)
    {
        float total = 0f;
        foreach (var p in _config.Buildings)
            if (IsAvailable(p, counts)) total += WeightOf(p);
        if (total <= 0f) return null;

        float roll = (float)_random.NextDouble() * total;
        foreach (var p in _config.Buildings)
        {
            if (!IsAvailable(p, counts)) continue;
            roll -= WeightOf(p);
            if (roll <= 0f) return p;
        }
        return null;
    }

    private static bool IsAvailable(BuildingPreset p, Dictionary<BuildingPreset, int> counts)
    {
        if (p == null || !p.IsPlaceable || p.Weight <= 0f) return false;
        counts.TryGetValue(p, out int c);
        return c < p.MaxCount;
    }

    /// <summary>
    /// Расстояние в клетках (Чебышёв) от дороги или площади до окрестных клеток.
    /// </summary>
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

    /// <summary>
    /// Ищет место для здания вдоль дороги с учётом зоны. Если у дома со входом нет прохода к двери, он ставится без входа.
    /// </summary>
    private bool TryPlaceFromPreset(BuildingPreset preset, Vector2Int center, int r, Dictionary<Vector2Int, int> distToRoad, Transform parent)
    {
        var candidates = new List<(Vector2Int pos, float key)>();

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

        bool wantEntrance = RollEnterable(preset);
        int passes = wantEntrance && preset.Visual == BuildingVisual.Procedural ? 2 : 1;
        for (int pass = 0; pass < passes; pass++)
        {
            bool withEntrance = wantEntrance && pass == 0;

            foreach (var (pos, _) in candidates)
            {
                if (!IsAreaFree(pos, preset.Size, _config.BuildingSpacing)) continue;
                if (!FootprintBuildable(pos, preset.Size)) continue;
                if (withEntrance && !HasFrontAccess(pos, preset.Size, distToRoad)) continue;

                PlaceBuilding(preset, pos, preset.Size, parent, enterable: withEntrance);
                if (withEntrance) _enterableInVillage++;
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Решает, будет ли у дома вход: сначала добирается минимум на деревню, затем бросается шанс пресета.
    /// </summary>
    private bool RollEnterable(BuildingPreset preset)
    {
        if (!preset.Enterable) return false;
        if (_enterableInVillage < _config.MinEnterablePerVillage) return true;
        return _random.NextDouble() < preset.EnterChance;
    }

    /// <summary>Перед дверью (южная сторона) должна быть свободная клетка, от которой недалеко до дороги.</summary>
    private bool HasFrontAccess(Vector2Int pos, Vector2Int size, Dictionary<Vector2Int, int> distToRoad)
    {
        var front = new Vector2Int(pos.x + size.x / 2, pos.y - 1);
        return IsBuildable(front)
               && distToRoad.TryGetValue(front, out int d)
               && d >= 1 && d <= _config.MaxRoadDistance;
    }

    /// <summary>
    /// Здание должно стоять вдоль дороги: ближайшая клетка футпринта в пределах MaxRoadDistance.
    /// </summary>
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

    /// <summary>
    /// Футпринт свободен, а в зазоре вокруг нет других зданий; дороги и забор зазору не мешают.
    /// </summary>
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

    private bool HasSortingLayer =>
        !string.IsNullOrEmpty(_config.BuildingSortingLayer) && SortingLayer.NameToID(_config.BuildingSortingLayer) != 0;

    private void ApplySorting(SpriteRenderer sr, int order)
    {
        if (HasSortingLayer) sr.sortingLayerName = _config.BuildingSortingLayer;
        sr.sortingOrder = order;
    }

    /// <summary>
    /// Ставит здание (процедурное или префаб), резервирует его клетки и при необходимости добавляет вход.
    /// </summary>
    private void PlaceBuilding(BuildingPreset preset, Vector2Int position, Vector2Int size, Transform parent, bool isPlaza = false, bool enterable = false)
    {
        GameObject obj;
        if (preset.Visual == BuildingVisual.Procedural)
        {
            obj = CreateProceduralBuilding(preset, position, size, parent, isPlaza, enterable);
        }
        else
        {
            Vector3 worldPos = new Vector3(position.x + size.x / 2f, position.y + size.y / 2f, 0);
            obj = _container.Instantiate(preset.Prefab, worldPos, Quaternion.identity, parent);
        }

        string fullId = BuildingPrefix + preset.Id;
        var worldObj = obj.GetComponent<WorldObject>();
        if (worldObj == null) worldObj = obj.AddComponent<WorldObject>();
        worldObj.ObjectId = fullId;
        worldObj.Position = position;
        worldObj.Size = size;

        for (int x = position.x; x < position.x + size.x; x++)
        for (int y = position.y; y < position.y + size.y; y++)
            _context.MarkOccupied(new Vector2Int(x, y), fullId);

        foreach (var sr in obj.GetComponentsInChildren<SpriteRenderer>())
            ApplySorting(sr, -position.y);

        if (!isPlaza && enterable) AddEntrance(obj, preset, position, size);

        _placedBuildings.Add((position, size));
    }

    /// <summary>Дом или колодец из процедурного спрайта. Pivot спрайта снизу, поэтому объект стоит на нижней границе футпринта.</summary>
    private GameObject CreateProceduralBuilding(BuildingPreset preset, Vector2Int position, Vector2Int size, Transform parent, bool isPlaza, bool enterable)
    {
        var go = new GameObject(string.IsNullOrEmpty(preset.Id) ? "Building" : preset.Id);
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(position.x + size.x / 2f, position.y, 0f);

        var renderer = go.AddComponent<SpriteRenderer>();
        var collider = go.AddComponent<BoxCollider2D>();

        if (isPlaza)
        {
            renderer.sprite = VillageArt.GetWell();
            collider.size = new Vector2(1.7f, 0.9f);
            collider.offset = new Vector2(0f, 0.5f);
        }
        else
        {
            int style = _random.Next(VillageArt.HouseStyleCount);
            renderer.sprite = VillageArt.GetHouse(size.x, size.y, style, enterable);
            collider.size = new Vector2(size.x - 0.2f, size.y * 0.55f);
            collider.offset = new Vector2(0f, size.y * 0.3f);
        }
        return go;
    }

    /// <summary>
    /// Добавляет у двери зону взаимодействия, ведущую в интерьер дома.
    /// </summary>
    private void AddEntrance(GameObject house, BuildingPreset preset, Vector2Int position, Vector2Int size)
    {
        float centerX = position.x + size.x / 2f;

        var door = new GameObject("Door");
        door.transform.SetParent(house.transform, true);
        door.transform.position = new Vector3(centerX, position.y + 0.2f, 0f);

        int layer = LayerMask.NameToLayer("Interactable");
        if (layer >= 0) door.layer = layer;
        else Debug.LogWarning("[VillageGenerator] Нет физического слоя Interactable — в дом нельзя будет войти");

        var trigger = door.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(2f, 1.6f);

        var entrance = door.AddComponent<HouseEntrance>();
        entrance.Setup(preset, _interiorsRoot, _container, new Vector3(centerX, position.y - 1.3f, 0f), _random.Next());
    }

    /// <summary>
    /// Квадратный забор вокруг деревни. Там, где дороги пересекают забор, остаётся проём — ворота.
    /// Забор не ставится на непригодных клетках (вода, песок): там деревню прикрывает сам берег.
    /// </summary>
    private void BuildFence(Vector2Int center, int radius, HashSet<Vector2Int> roads, Transform villageParent)
    {
        if (!_config.BuildFence) return;
        bool hasFenceArt = _config.FencePrefab != null || (_config.Tileset != null && _config.Tileset.HasFence) || _config.UseProceduralArt;
        if (!hasFenceArt) return;

        int f = radius + _config.FenceMargin;
        var fence = new HashSet<Vector2Int>();
        var openings = new HashSet<Vector2Int>();

        for (int dx = -f; dx <= f; dx++)
        for (int dy = -f; dy <= f; dy++)
        {
            if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) != f) continue;

            var cell = center + new Vector2Int(dx, dy);
            if (roads.Contains(cell)) openings.Add(cell);
            else if (IsBuildable(cell)) fence.Add(cell);
        }

        var fenceParent = new GameObject("Fence").transform;
        fenceParent.SetParent(villageParent);

        bool customGates = _config.GatePrefab != null;
        if (customGates) PlaceCustomGates(openings, fenceParent);

        foreach (var cell in fence)
        {
            bool gatePost = !customGates && TouchesAny(cell, openings);
            if (CreateFencePiece(cell, fence, gatePost, fenceParent))
                _context.MarkOccupied(cell, FenceId);
        }
    }

    private static bool TouchesAny(Vector2Int cell, HashSet<Vector2Int> set)
    {
        foreach (var dir in Dirs)
            if (set.Contains(cell + dir)) return true;
        return false;
    }

    private bool CreateFencePiece(Vector2Int cell, HashSet<Vector2Int> fence, bool gatePost, Transform parent)
    {
        if (_config.FencePrefab != null)
        {
            var piece = _container.Instantiate(_config.FencePrefab, new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0f), Quaternion.identity, parent);
            foreach (var sr in piece.GetComponentsInChildren<SpriteRenderer>()) ApplySorting(sr, -cell.y);
            return true;
        }

        int mask = 0;
        if (fence.Contains(cell + Vector2Int.up)) mask |= VillageArt.FenceN;
        if (fence.Contains(cell + Vector2Int.right)) mask |= VillageArt.FenceE;
        if (fence.Contains(cell + Vector2Int.down)) mask |= VillageArt.FenceS;
        if (fence.Contains(cell + Vector2Int.left)) mask |= VillageArt.FenceW;

        if (_config.Tileset != null && _config.Tileset.HasFence)
        {
            var tile = new GameObject("FenceSection");
            tile.transform.SetParent(parent);
            tile.transform.position = new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0f);

            var tileRenderer = tile.AddComponent<SpriteRenderer>();
            tileRenderer.sprite = _config.Tileset.GetFence(mask);
            ApplySorting(tileRenderer, -cell.y);

            var tileCollider = tile.AddComponent<BoxCollider2D>();
            tileCollider.size = new Vector2(1f, 0.8f);
            return true;
        }

        var go = new GameObject("FenceSection");
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(cell.x + 0.5f, cell.y, 0f);

        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = VillageArt.GetFence(mask, gatePost);
        ApplySorting(renderer, -cell.y);

        var collider = go.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(1f, 0.6f);
        collider.offset = new Vector2(0f, 0.4f);
        return true;
    }

    /// <summary>
    /// Ставит GatePrefab по центру каждого проёма в заборе.
    /// </summary>
    private void PlaceCustomGates(HashSet<Vector2Int> openings, Transform parent)
    {
        var visited = new HashSet<Vector2Int>();
        foreach (var start in openings)
        {
            if (!visited.Add(start)) continue;

            Vector2Int min = start, max = start;
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                var cur = queue.Dequeue();
                min = Vector2Int.Min(min, cur);
                max = Vector2Int.Max(max, cur);
                foreach (var dir in Dirs)
                {
                    var n = cur + dir;
                    if (openings.Contains(n) && visited.Add(n)) queue.Enqueue(n);
                }
            }

            var pos = new Vector3((min.x + max.x + 1) / 2f, (min.y + max.y + 1) / 2f, 0f);
            var gate = _container.Instantiate(_config.GatePrefab, pos, Quaternion.identity, parent);
            foreach (var sr in gate.GetComponentsInChildren<SpriteRenderer>()) ApplySorting(sr, -min.y);
        }
    }

    private void PlaceDecor(Vector2Int center, int radius, HashSet<Vector2Int> roads, Transform villageParent)
    {
        bool tilesetProps = _config.Tileset != null && _config.Tileset.HasProps;
        if (!_config.BuildDecor || (!tilesetProps && !_config.UseProceduralArt)) return;

        var decorParent = new GameObject("Decor").transform;
        decorParent.SetParent(villageParent);

        if (!tilesetProps) PlaceLamps(roads, decorParent);
        PlaceProps(decorParent);
        if (!tilesetProps) PlaceFlowers(center, radius, decorParent);
    }

    /// <summary>
    /// Фонари вдоль дорог с минимальным расстоянием между ними.
    /// </summary>
    private void PlaceLamps(HashSet<Vector2Int> roads, Transform parent)
    {
        int target = Mathf.RoundToInt(roads.Count * _config.LampsPerRoadCell);
        if (target <= 0 || roads.Count == 0) return;

        var roadList = new List<Vector2Int>(roads);
        var lamps = new List<Vector2Int>();

        for (int attempt = 0; attempt < target * 20 && lamps.Count < target; attempt++)
        {
            Vector2Int cell = roadList[_random.Next(roadList.Count)] + Dirs[_random.Next(Dirs.Length)];
            if (roads.Contains(cell) || !IsBuildable(cell)) continue;

            bool tooClose = false;
            foreach (var other in lamps)
            {
                if (Mathf.Max(Mathf.Abs(other.x - cell.x), Mathf.Abs(other.y - cell.y)) < 6) { tooClose = true; break; }
            }
            if (tooClose) continue;

            lamps.Add(cell);
            SpawnDecor(VillageArt.GetLamp(), cell, parent, -cell.y, solid: true);
        }
    }

    /// <summary>Бочки и ящики у стен домов — деревня выглядит жилой.</summary>
    private void PlaceProps(Transform parent)
    {
        foreach (var (pos, size) in _placedBuildings)
        {
            if (_random.NextDouble() > _config.PropChancePerBuilding) continue;

            var candidates = new List<Vector2Int>();
            for (int k = 0; k < 2; k++)
            {
                candidates.Add(new Vector2Int(pos.x - 1, pos.y + k));
                candidates.Add(new Vector2Int(pos.x + size.x, pos.y + k));
            }

            for (int tries = 0; tries < 4; tries++)
            {
                Vector2Int cell = candidates[_random.Next(candidates.Count)];
                if (!IsBuildable(cell)) continue;

                Sprite sprite = PickPropSprite();
                SpawnDecor(sprite, cell, parent, -cell.y, solid: true);
                break;
            }
        }
    }

    private Sprite PickPropSprite()
    {
        if (_config.Tileset != null && _config.Tileset.HasProps)
            return _config.Tileset.Props[_random.Next(_config.Tileset.Props.Length)];

        return _random.Next(2) == 0 ? VillageArt.GetCrate() : VillageArt.GetBarrel();
    }

    /// <summary>
    /// Цветы на траве. Лежат на земле, поэтому рисуются под всеми объектами.
    /// </summary>
    private void PlaceFlowers(Vector2Int center, int radius, Transform parent)
    {
        for (int i = 0; i < _config.FlowerPatches; i++)
        {
            var offset = new Vector2Int(_random.Next(-radius, radius + 1), _random.Next(-radius, radius + 1));
            if (offset.sqrMagnitude > radius * radius) continue;

            Vector2Int cell = center + offset;
            if (!IsBuildable(cell)) continue;

            SpawnDecor(VillageArt.GetFlowers(_random.Next(4)), cell, parent, -2000, solid: false);
        }
    }

    private void SpawnDecor(Sprite sprite, Vector2Int cell, Transform parent, int order, bool solid)
    {
        var go = new GameObject(sprite.name);
        go.transform.SetParent(parent);
        go.transform.position = new Vector3(cell.x + 0.5f, cell.y, 0f);

        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        ApplySorting(renderer, order);

        if (solid)
        {
            var collider = go.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(0.6f, 0.4f);
            collider.offset = new Vector2(0f, 0.25f);
        }

        _context.MarkOccupied(cell, DecorId);
    }
}
