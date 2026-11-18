using UnityEngine;

/// <summary>
/// Зона деревни, в которой предпочтительно размещать здание.
/// </summary>
public enum VillageZone
{
    Anywhere,
    Center,
    Outskirts
}

/// <summary>
/// Откуда берётся внешний вид здания.
/// </summary>
public enum BuildingVisual
{
    Procedural,
    Prefab
}

/// <summary>
/// Пресет здания деревни: как оно выглядит, сколько клеток занимает и сколько таких зданий нужно.
/// Интерактивность префаба задаётся самим префабом (IInteractable + Collider2D на слое Interactable).
/// </summary>
[CreateAssetMenu(fileName = "BuildingPreset", menuName = "World/Village/Building Preset")]
public class BuildingPreset : ScriptableObject
{
    [Tooltip("Попадёт в ObjectId здания")]
    public string Id;

    [Tooltip("Procedural — здание рисуется из кода, Prefab — используется префаб")]
    public BuildingVisual Visual = BuildingVisual.Procedural;

    [Tooltip("Нужен только при Visual = Prefab")]
    public GameObject Prefab;

    [Tooltip("Размер в клетках. У процедурного дома крыша добавляется сверху")]
    public Vector2Int Size = new Vector2Int(3, 3);

    [Header("Количество")]
    [Tooltip("Сколько таких зданий минимум в каждой деревне")]
    [Min(0)] public int MinCount = 0;
    [Min(1)] public int MaxCount = 1;
    [Tooltip("Чем больше вес, тем чаще встречается")]
    [Min(0f)] public float Weight = 1f;

    [Header("Размещение")]
    public VillageZone Zone = VillageZone.Anywhere;

    [Header("Вход в здание")]
    [Tooltip("В некоторые дома этого типа можно войти")]
    public bool Enterable = false;
    [Tooltip("Шанс, что у дома будет вход")]
    [Range(0f, 1f)] public float EnterChance = 0.5f;
    [Tooltip("Своя комната. Если пусто, рисуется из кода")]
    public GameObject InteriorPrefab;
    [Tooltip("Размер комнаты в клетках, минимум 8×7")]
    public Vector2Int InteriorSize = new Vector2Int(12, 9);

    /// <summary>Есть ли что показывать: процедурный вид или назначенный префаб.</summary>
    public bool IsPlaceable => Visual == BuildingVisual.Procedural || Prefab != null;
}
