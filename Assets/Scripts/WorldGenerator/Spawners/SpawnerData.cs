using UnityEngine;

[CreateAssetMenu(fileName = "SpawnerData", menuName = "World/Spawner Data")]
public class SpawnerData : ScriptableObject
{
    public string SpawnerName;
    public WorldObjectData[] ObjectsForSpawn;          
    public SpawnMode SpawnMode;           // Fixed или Density

    // Для Fixed режима
    public int MinFixedCount = 5;
    public int MaxFixedCount = 10;
    // Итоговое количество = Random.Range(minFixedCount, maxFixedCount)

    // Для Density режима
    public float DensityPerUnit = 0.05f;  // 5% площади
    public int MinCount = 1;
    public int MaxCount = 50;

    // Условия появления
    public ISpawnCondition[] Conditions;    // Где можно ставить

    // Кластеризация
    public bool UseClustering = false;
    public float ClusterRadius = 3f;
    public int ClusterSize = 3;

    // Расстояние между объектами
    public float MinDistance = 1f;
}

public enum SpawnMode
{
    Fixed,   // Точное количество
    Density  // Плотность на площадь
}

[System.Serializable]
public class WorldObjectData
{
    public GameObject Prefab;
    public Vector2Int Size = Vector2Int.one; // 1x1 по умолчанию
    public string Id;
}