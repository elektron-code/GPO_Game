using UnityEngine;

[CreateAssetMenu(fileName = "SpawnerData", menuName = "World/Spawner Data")]
public class SpawnerData : ScriptableObject
{
    public string SpawnerName;
    public WorldObjectData[] ObjectsForSpawn;    

    [Header("Spawn Mode")]
    public SpawnMode SpawnMode;           // Fixed или Density

    [Header("Placement Mode")]
    public PlacementMode PlacementMode = PlacementMode.Random;

    [Header("Noise Settings (для PlacementMode = Noise)")]
    public NoisePlacementSettings NoiseSettings = new NoisePlacementSettings();

    [Header("Fixed Settings")]
    public int MinFixedCount = 5;
    public int MaxFixedCount = 10;
    // Итоговое количество = Random.Range(minFixedCount, maxFixedCount)

    [Header("Density Settings")] 
    public float DensityPerUnit = 0.05f;  // 5% площади
    public int MinCount = 1;
    public int MaxCount = 50;

    [Header("Spawn Conditions")]
    [SerializeReference]
    public ISpawnCondition[] Conditions;

    [Header("Distance")]
    public float MinDistance = 1f; // Минимальное расстояние между объектами этого спавнера

    [Header("Cluster Settings")]
    public bool UseClustering = false;
    public int ClusterSizeMin = 2;       // Минимальное количество объектов в кластере
    public int ClusterSizeMax = 4;       // Максимальное количество объектов в кластере
    public float ClusterRadiusMin = 2f;  // Минимальный радиус кластера
    public float ClusterRadiusMax = 4f;  // Максимальный радиус кластера
    public float ClusterMinDistance = 5f; // Минимальное расстояние между кластерами
}

[System.Serializable]
public class WorldObjectData
{
    public GameObject Prefab;
    public Vector2Int Size = Vector2Int.one; // 1x1 по умолчанию
    public string Id; // Важно проверить чтобы Id был таким же, как и на компоненте WorldObject на префабе
}

[System.Serializable]
public class NoisePlacementSettings
{
    [Tooltip("Масштаб шума (чем меньше, тем крупнее детали)")]
    public float Scale = 0.05f;

    [Tooltip("Количество октав (слоёв шума)")]
    public int Octaves = 2;

    [Tooltip("Насколько сильно каждая следующая октава влияет")]
    public float Persistence = 0.5f;

    [Tooltip("Насколько увеличивается частота с каждой октавой")]
    public float Lacunarity = 2f;

    [Header("Threshold Range")]
    [Tooltip("Минимальный порог (0-1)")]
    [Range(0f, 1f)]
    public float MinThreshold = 0.4f;

    [Tooltip("Максимальный порог (0-1)")]
    [Range(0f, 1f)]
    public float MaxThreshold = 0.6f;

    [Tooltip("Смещение Seed'а для этого спавнера")]
    public int SeedOffset = 0;
}

public enum PlacementMode
{
    Random,     // Равномерное случайное
    Noise      // На основе шума Перлина
}

public enum SpawnMode
{
    Fixed,   // Точное количество
    Density  // Плотность на площадь
}