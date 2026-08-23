using UnityEngine;

[CreateAssetMenu(fileName = "SpawnerData", menuName = "World/Spawner Data")]
public class SpawnerData : ScriptableObject
{
    public string SpawnerName;
    public WorldObjectData[] ObjectsForSpawn;          
    public SpawnMode SpawnMode;           // Fixed или Density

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

    [Header("Cluster Settings")]
    public bool UseClustering = false;
    public float ClusterRadius = 3f;
    public int ClusterSize = 3;

    [Header("Distance")]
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