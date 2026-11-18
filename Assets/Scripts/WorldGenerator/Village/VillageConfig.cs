using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Планировка деревни.
/// </summary>
public enum VillageLayout
{
    Cross,
    Street,
    Ring,
    Grid
}

/// <summary>
/// Настройки генерации деревни.
/// </summary>
[CreateAssetMenu(fileName = "VillageConfig", menuName = "World/Village/Village Config")]
public class VillageConfig : ScriptableObject
{
    [Header("Количество и расположение")]
    [Min(1)] public int VillageCount = 1;
    [Tooltip("Радиус деревни в клетках")]
    [Min(8)] public int Radius = 18;
    [Tooltip("Минимальное расстояние между центрами деревень")]
    public int MinDistanceBetweenVillages = 50;
    [Tooltip("Индексы слоёв карты, на которых можно строить")]
    public int[] AllowedLayerIndexes;
    [Tooltip("Доля клеток в радиусе, пригодных для строительства")]
    [Range(0.3f, 1f)] public float MinBuildableFraction = 0.85f;
    [Tooltip("Максимальный перепад высот внутри деревни")]
    [Range(0f, 1f)] public float MaxHeightDelta = 0.15f;
    [Tooltip("Сколько случайных точек проверять при поиске места")]
    public int SiteSearchAttempts = 300;

    [Header("Разнообразие")]
    [Tooltip("Радиус каждой деревни = Radius ± это значение")]
    [Min(0)] public int RadiusVariation = 5;
    [Tooltip("Доступные планировки. Пусто — любые")]
    public VillageLayout[] AllowedLayouts;
    [Tooltip("Насколько сильно различается набор зданий в деревнях")]
    [Range(0f, 1f)] public float BuildingMixVariation = 0.6f;

    [Header("Связь деревень")]
    [Tooltip("Соединять деревни дорогами")]
    public bool ConnectVillages = true;
    [Tooltip("Штраф за поворот. Чем больше, тем прямее дорога между деревнями")]
    [Min(0f)] public float RoadTurnPenalty = 3f;

    [Header("Центр")]
    [Tooltip("Колодец или площадь в центре")]
    public BuildingPreset Plaza;

    [Header("Дороги")]
    [Tooltip("Свой тайл дороги. Работает, если выключен Use Procedural Art")]
    public TileBase RoadTile;
    public int RoadSortingOrder = 1;
    [Range(1, 3)] public int RoadWidth = 2;
    [Tooltip("Расстояние между боковыми улицами")]
    public int LaneSpacing = 8;
    [Range(0f, 1f)] public float LaneChance = 0.8f;
    public Vector2Int LaneLengthRange = new Vector2Int(5, 10);

    [Header("Забор")]
    public bool BuildFence = true;
    [Tooltip("Отступ забора от радиуса деревни")]
    [Min(1)] public int FenceMargin = 3;
    [Tooltip("Своя секция забора 1×1. Если пусто, рисуется из кода")]
    public GameObject FencePrefab;
    [Tooltip("Свои ворота. Ставятся по центру проёма вместо столбов")]
    public GameObject GatePrefab;

    [Header("Внешний вид")]
    [Tooltip("Готовые спрайты дорог, забора и декора. Если задан, из кода они не рисуются")]
    public VillageTileset Tileset;
    [Tooltip("Рисовать дороги, забор, дома и декор из кода. Выключите, когда появятся свои спрайты")]
    public bool UseProceduralArt = true;
    [Tooltip("Фонари, бочки, ящики и цветы")]
    public bool BuildDecor = true;
    public float LampsPerRoadCell = 0.06f;
    [Range(0f, 1f)] public float PropChancePerBuilding = 0.6f;
    [Min(0)] public int FlowerPatches = 10;

    [Header("Здания")]
    public BuildingPreset[] Buildings;
    [Tooltip("Сколько домов со входом будет в каждой деревне минимум")]
    [Min(0)] public int MinEnterablePerVillage = 1;
    public Vector2Int BuildingCountRange = new Vector2Int(8, 14);
    [Tooltip("Максимальное расстояние от здания до дороги")]
    [Min(1)] public int MaxRoadDistance = 2;
    public string BuildingSortingLayer = "PlacedObjects";
    [Tooltip("Зазор между зданиями")]
    [Min(0)] public int BuildingSpacing = 1;
    [Tooltip("Случайный разброс позиции, чтобы дома не стояли по линейке")]
    public float PlacementJitter = 4f;
}
