using UnityEngine;
using UnityEngine.Tilemaps;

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
    [Tooltip("Индексы слоёв карты (LayerMap), на которых можно строить")]
    public int[] AllowedLayerIndexes;
    [Tooltip("Какая доля клеток внутри радиуса должна быть пригодна для строительства")]
    [Range(0.3f, 1f)] public float MinBuildableFraction = 0.85f;
    [Tooltip("Максимальный перепад высот внутри деревни (по HeightMap)")]
    [Range(0f, 1f)] public float MaxHeightDelta = 0.15f;
    [Tooltip("Сколько случайных точек проверять при поиске места")]
    public int SiteSearchAttempts = 300;

    [Header("Центр")]
    [Tooltip("Площадь/колодец в центре (необязательно)")]
    public BuildingPreset Plaza;

    [Header("Дороги")]
    [Tooltip("Тайл дороги (необязательно — без него дороги только резервируют место)")]
    public TileBase RoadTile;
    public int RoadSortingOrder = 1;
    [Range(1, 3)] public int RoadWidth = 2;
    [Tooltip("Расстояние между боковыми улицами вдоль главных дорог")]
    public int LaneSpacing = 8;
    [Range(0f, 1f)] public float LaneChance = 0.8f;
    public Vector2Int LaneLengthRange = new Vector2Int(5, 10);

    [Header("Здания")]
    public BuildingPreset[] Buildings;
    [Tooltip("Сколько зданий нужно в деревне (min..max)")]
    public Vector2Int BuildingCountRange = new Vector2Int(8, 14);
    [Tooltip("Максимальное расстояние от здания до дороги (клетки)")]
    [Min(1)] public int MaxRoadDistance = 2;
    [Tooltip("Sorting Layer, в который попадают здания (как у деревьев и камней)")]
    public string BuildingSortingLayer = "PlacedObjects";
    [Tooltip("Свободный зазор между зданиями")]
    [Min(0)] public int BuildingSpacing = 1;
    [Tooltip("Случайный разброс при выборе места (клетки), чтобы деревня не выглядела по линейке")]
    public float PlacementJitter = 4f;
}
