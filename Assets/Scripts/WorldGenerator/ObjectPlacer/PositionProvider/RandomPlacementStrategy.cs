using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Стратегия случайного размещения объектов.
/// </summary>
public class RandomPlacementStrategy : BasePlacementStrategy
{
    public override Vector2Int GetPosition(SpawnerData spawner, WorldObjectData objectData, WorldContext context, System.Random random)
    {
        Vector2Int size = objectData.Size;

        for (int attempt = 0; attempt < MAX_ATTEMPTS; attempt++)
        {
            int x = random.Next(0, context.Size - size.x);
            int y = random.Next(0, context.Size - size.y);
            Vector2Int pos = new Vector2Int(x, y);

            if (IsValidPosition(pos, size, spawner, context))
            {
                return pos;
            }
        }

        return new Vector2Int(-1, -1);
    }

    public override Vector2Int GetClusterCenter(SpawnerData spawner, WorldContext context, System.Random random, List<Vector2Int> existingClusterCenters)
    {
        for (int attempt = 0; attempt < CLUSTER_CENTER_ATTEMPTS; attempt++)
        {
            int x = random.Next(0, context.Size);
            int y = random.Next(0, context.Size);
            Vector2Int pos = new Vector2Int(x, y);

            if (context.IsOccupied(pos, Vector2Int.one))
                continue;

            // Проверяем расстояние до других кластеров
            bool tooClose = false;
            foreach (var center in existingClusterCenters)
            {
                float distance = Vector2Int.Distance(pos, center);
                if (distance < spawner.ClusterMinDistance)
                {
                    tooClose = true;
                    break;
                }
            }
            if (tooClose) continue;

            return pos;
        }

        return new Vector2Int(-1, -1);
    }

    public override List<Vector2Int> GetClusterPositions(SpawnerData spawner, Vector2Int center, WorldContext context, System.Random random)
    {
        List<Vector2Int> positions = new List<Vector2Int>();

        int clusterSize = random.Next(spawner.ClusterSizeMin, spawner.ClusterSizeMax + 1);
        float radius = (float)random.NextDouble() * (spawner.ClusterRadiusMax - spawner.ClusterRadiusMin) + spawner.ClusterRadiusMin;

        for (int i = 0; i < clusterSize * 3; i++)
        {
            int dx = (int)((random.NextDouble() * 2 - 1) * radius);
            int dy = (int)((random.NextDouble() * 2 - 1) * radius);

            // Проверяем, что точка внутри круга
            if (dx * dx + dy * dy > radius * radius)
                continue;

            Vector2Int pos = center + new Vector2Int(dx, dy);

            if (!context.IsWithinBounds(pos)) continue;
            if (context.IsOccupied(pos, Vector2Int.one)) continue;

            // Проверяем с учётом уже найденных позиций
            if (!IsValidPositionWithTempList(pos, Vector2Int.one, spawner, context, positions))
                continue;

            positions.Add(pos);
        }

        return positions;
    }
}