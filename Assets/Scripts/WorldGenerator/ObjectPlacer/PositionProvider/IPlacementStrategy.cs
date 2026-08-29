using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Стратегия определения позиций для размещения объектов в мире.
/// </summary>
public interface IPlacementStrategy
{
    /// <summary>
    /// Получить позицию для одиночного объекта.
    /// </summary>
    Vector2Int GetPosition(SpawnerData spawner, WorldObjectData objectData, WorldContext context, System.Random random);

    /// <summary>
    /// Получить центр кластера.
    /// </summary>
    Vector2Int GetClusterCenter(SpawnerData spawner, WorldContext context, System.Random random, List<Vector2Int> existingClusterCenters);

    /// <summary>
    /// Получить список позиций для кластера.
    /// </summary>
    List<Vector2Int> GetClusterPositions(SpawnerData spawner, Vector2Int center, WorldContext context, System.Random random);
}