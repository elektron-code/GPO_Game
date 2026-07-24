using UnityEngine;

public class PerlinNoiseGenerator : INoiseGenerator
{
    public float[,] GenerateNoiseMap(
        int width,
        int height,
        float scale,
        int seed,
        int octaves,
        float persistence,
        float lacunarity,
        Vector2 offset)
    {
        float[,] noiseMap = new float[width, height];

        System.Random random = new System.Random(seed);

        Vector2[] octaveOffsets = new Vector2[octaves];
        for (int i = 0; i < octaves; i++)
        {
            float offsetX = random.Next(-100000, 100000) + offset.x;
            float offsetY = random.Next(-100000, 100000) + offset.y;
            octaveOffsets[i] = new Vector2(offsetX, offsetY);
        }

        if (scale <= 0)
            scale = 0.0001f;

        float maxNoiseHeight = float.MinValue;
        float minNoiseHeight = float.MaxValue;

        float halfWidth = width / 2f;
        float halfHeight = height / 2f;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float amplitude = 1;
                float frequency = 1;
                float noiseHeight = 0;

                for (int i = 0; i < octaves; i++)
                {
                    // Убедимся, что координаты не целые числа
                    float sampleX = (x - halfWidth + 0.1f) / scale * frequency + octaveOffsets[i].x;
                    float sampleY = (y - halfHeight + 0.1f) / scale * frequency + octaveOffsets[i].y;

                    float perlinValue = Mathf.PerlinNoise(sampleX, sampleY);

                    // Нормализуем значение от -1 до 1 для более естественного шума
                    perlinValue = perlinValue * 2 - 1;

                    noiseHeight += perlinValue * amplitude;

                    amplitude *= persistence;
                    frequency *= lacunarity;
                }

                if (noiseHeight > maxNoiseHeight)
                    maxNoiseHeight = noiseHeight;
                if (noiseHeight < minNoiseHeight)
                    minNoiseHeight = noiseHeight;

                noiseMap[x, y] = noiseHeight;
            }
        }

        // Нормализуем значения в диапазон 0..1
        float range = maxNoiseHeight - minNoiseHeight;
        if (range <= 0)
        {
            range = 1f; // Избегаем деления на ноль
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                noiseMap[x, y] = (noiseMap[x, y] - minNoiseHeight) / range;
            }
        }

        return noiseMap;
    }
}