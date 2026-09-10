using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Базовый класс для стратегий размещения с общей логикой проверки.
/// </summary>
public abstract class BasePlacementStrategy : IPlacementStrategy
{
    protected const int MAX_ATTEMPTS = 200;
    protected const int CLUSTER_CENTER_ATTEMPTS = 200;

    public abstract Vector2Int GetPosition(SpawnerData spawner, WorldObjectData objectData, WorldContext context, System.Random random);

    public abstract Vector2Int GetClusterCenter(SpawnerData spawner, WorldContext context, System.Random random, List<Vector2Int> existingClusterCenters);

    public abstract List<Vector2Int> GetClusterPositions(SpawnerData spawner, Vector2Int center, WorldContext context, System.Random random);

    /// <summary>
    /// Проверяет, валидна ли позиция для размещения объекта.
    /// </summary>
    protected bool IsValidPosition(Vector2Int position, Vector2Int size, SpawnerData spawner, WorldContext context)
    {
        if (!context.IsWithinBounds(position, size))
            return false;

        if (context.IsOccupied(position, size))
            return false;

        // Проверка расстояния до других объектов ЭТОГО спавнера
        if (spawner.MinDistance > 0)
        {
            float minDist = spawner.MinDistance + 1;
            int radius = Mathf.CeilToInt(minDist);

            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    if (dx == 0 && dy == 0) continue;

                    Vector2Int checkPos = position + new Vector2Int(dx, dy);
                    if (!context.IsWithinBounds(checkPos)) continue;

                    string objectId = context.PlacedMap[checkPos.x, checkPos.y];
                    if (string.IsNullOrEmpty(objectId)) continue;

                    if (objectId.StartsWith(spawner.SpawnerName))
                    {
                        float distance = Vector2Int.Distance(position, checkPos);
                        if (distance < minDist) return false;
                    }
                }
            }
        }

        if (spawner.Conditions != null)
        {
            foreach (var condition in spawner.Conditions)
            {
                if (condition != null && !condition.CanPlace(position, size, context))
                    return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Проверяет позицию с учётом временного списка позиций кластера.
    /// </summary>
    protected bool IsValidPositionWithTempList(Vector2Int position, Vector2Int size, SpawnerData spawner, WorldContext context, List<Vector2Int> tempPositions)
    {
        if (!context.IsWithinBounds(position, size))
            return false;

        if (context.IsOccupied(position, size))
            return false;

        if (spawner.MinDistance > 0)
        {
            float minDist = spawner.MinDistance + 1;
            int radius = Mathf.CeilToInt(minDist);

            // Проверяем по PlacedMap
            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    if (dx == 0 && dy == 0) continue;

                    Vector2Int checkPos = position + new Vector2Int(dx, dy);
                    if (!context.IsWithinBounds(checkPos)) continue;

                    string objectId = context.PlacedMap[checkPos.x, checkPos.y];
                    if (!string.IsNullOrEmpty(objectId) && objectId.StartsWith(spawner.SpawnerName))
                    {
                        float distance = Vector2Int.Distance(position, checkPos);
                        if (distance < minDist) return false;
                    }
                }
            }

            // Проверяем по временному списку
            foreach (var tempPos in tempPositions)
            {
                float distance = Vector2Int.Distance(position, tempPos);
                if (distance < minDist) return false;
            }
        }

        if (spawner.Conditions != null)
        {
            foreach (var condition in spawner.Conditions)
            {
                if (condition != null && !condition.CanPlace(position, size, context))
                    return false;
            }
        }

        return true;
    }
}