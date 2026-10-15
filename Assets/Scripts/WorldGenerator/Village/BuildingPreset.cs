using UnityEngine;

/// <summary>
/// Зона деревни, в которой предпочтительно размещать здание.
/// </summary>
public enum VillageZone
{
    Anywhere,
    Center,     // Ближе к площади (рынок, таверна, доска заданий)
    Outskirts   // Ближе к краю (кладбище, мельница, кузница)
}

/// <summary>
/// Пресет здания деревни: какой префаб ставить, сколько клеток он занимает и сколько таких зданий нужно.
/// Интерактивность задаётся самим префабом (IInteractable + Collider2D на слое Interactable).
/// </summary>
[CreateAssetMenu(fileName = "BuildingPreset", menuName = "World/Village/Building Preset")]
public class BuildingPreset : ScriptableObject
{
    [Tooltip("Уникальный Id (попадёт в WorldObject.ObjectId)")]
    public string Id;

    public GameObject Prefab;

    [Tooltip("Размер в клетках (позиция префаба — центр прямоугольника)")]
    public Vector2Int Size = new Vector2Int(3, 3);

    [Header("Количество")]
    [Tooltip("Минимум зданий этого типа в деревне (ставятся в первую очередь)")]
    [Min(0)] public int MinCount = 0;
    [Tooltip("Максимум зданий этого типа в деревне")]
    [Min(1)] public int MaxCount = 1;
    [Tooltip("Вес при случайном добивании деревни до нужного числа домов")]
    [Min(0f)] public float Weight = 1f;

    [Header("Размещение")]
    public VillageZone Zone = VillageZone.Anywhere;
}
