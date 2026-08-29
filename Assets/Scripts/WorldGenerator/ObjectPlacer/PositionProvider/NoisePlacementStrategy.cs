using System.Collections.Generic;
using UnityEngine;

public class NoisePlacementStrategy : BasePlacementStrategy
{
    private readonly INoiseGenerator _noiseGenerator;
    private float[,] _noiseMap;
    private float _minThreshold;
    private float _maxThreshold;
    private bool _isInitialized;
    public NoisePlacementStrategy(INoiseGenerator noiseGenerator)
    {
        _noiseGenerator = noiseGenerator;
    }

    public void Initialize(SpawnerData spawner, int size, int baseSeed)
    {
        var settings = spawner.NoiseSettings;
        int seed = baseSeed + settings.SeedOffset;
        _minThreshold = settings.MinThreshold;
        _maxThreshold = settings.MaxThreshold;

        _noiseMap = _noiseGenerator.GenerateNoiseMap(
            size,
            size,
            settings.Scale,
            seed,
            settings.Octaves,
            settings.Persistence,
            settings.Lacunarity,
            Vector2.zero
        );

        _isInitialized = true;
    }

    private bool IsNoiseInRange(float noise)
    {
        return noise >= _minThreshold && noise <= _maxThreshold;
    }

    public override Vector2Int GetPosition(SpawnerData spawner, WorldObjectData objectData, WorldContext context, System.Random random)
    {
        if (!_isInitialized)
        {
            return new Vector2Int(-1, -1);
        }

        Vector2Int size = objectData.Size;

        for (int attempt = 0; attempt < MAX_ATTEMPTS; attempt++)
        {
            int x = random.Next(0, context.Size - size.x);
            int y = random.Next(0, context.Size - size.y);
            Vector2Int pos = new Vector2Int(x, y);

            if (!IsValidPosition(pos, size, spawner, context))
                continue;

            float noise = _noiseMap[x, y];
            if (IsNoiseInRange(noise))
            {
                return pos;
            }
        }

        return new Vector2Int(-1, -1);
    }

    public override Vector2Int GetClusterCenter(SpawnerData spawner, WorldContext context, System.Random random, List<Vector2Int> existingClusterCenters)
    {
        if (!_isInitialized)
        {
            return new Vector2Int(-1, -1);
        }

        for (int attempt = 0; attempt < CLUSTER_CENTER_ATTEMPTS; attempt++)
        {
            int x = random.Next(0, context.Size);
            int y = random.Next(0, context.Size);
            Vector2Int pos = new Vector2Int(x, y);

            if (context.IsOccupied(pos, Vector2Int.one))
                continue;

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

            float noise = _noiseMap[x, y];
            if (IsNoiseInRange(noise))
            {
                return pos;
            }
        }

        return new Vector2Int(-1, -1);
    }

    public override List<Vector2Int> GetClusterPositions(SpawnerData spawner, Vector2Int center, WorldContext context, System.Random random)
    {
        if (!_isInitialized)
        {
            return new List<Vector2Int>();
        }

        List<Vector2Int> positions = new List<Vector2Int>();

        int clusterSize = random.Next(spawner.ClusterSizeMin, spawner.ClusterSizeMax + 1);
        float radius = (float)random.NextDouble() * (spawner.ClusterRadiusMax - spawner.ClusterRadiusMin) + spawner.ClusterRadiusMin;

        for (int i = 0; i < clusterSize * 3; i++)
        {
            float angle = (float)(random.NextDouble() * 2 * Mathf.PI);
            float distance = (float)(random.NextDouble() * radius);

            int dx = (int)(Mathf.Cos(angle) * distance);
            int dy = (int)(Mathf.Sin(angle) * distance);

            Vector2Int pos = center + new Vector2Int(dx, dy);

            if (!context.IsWithinBounds(pos)) continue;
            if (context.IsOccupied(pos, Vector2Int.one)) continue;

            float noise = _noiseMap[pos.x, pos.y];
            if (!IsNoiseInRange(noise)) continue;

            if (!IsValidPositionWithTempList(pos, Vector2Int.one, spawner, context, positions))
                continue;

            positions.Add(pos);
        }

        return positions;
    }
}