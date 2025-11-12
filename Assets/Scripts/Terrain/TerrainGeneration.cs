using UnityEngine;
using UnityEngine.Tilemaps;

public class TerrainGeneration
{
    private BiomeGeneratorTilemap biomeGenerator;
    private MapGeneration mapGen;
    private Tilemap terrainTilemap;
    private int width, height;

    // Ссылки на тайлы
    private TileBase waterTile;
    private TileBase sandTile;
    private TileBase grassTile;
    private TileBase forestTile;
    private TileBase swampTile;
    private TileBase rockTile;
    private TileBase desertTile;
    private TileBase jungleTile;
    
    
    public TerrainGeneration(BiomeGeneratorTilemap biomeGenerator, MapGeneration mapGen)
    {
        this.biomeGenerator = biomeGenerator;
        this.mapGen = mapGen;
        this.terrainTilemap = biomeGenerator.terrainTilemap;
        this.width = biomeGenerator.width;
        this.height = biomeGenerator.height;

        // Инициализация тайлов
        waterTile = biomeGenerator.waterTile;
        sandTile = biomeGenerator.sandTile;
        grassTile = biomeGenerator.grassTile;
        forestTile = biomeGenerator.forestTile;
        swampTile = biomeGenerator.swampTile;
        rockTile = biomeGenerator.rockTile;
        desertTile = biomeGenerator.desertTile;
        jungleTile = biomeGenerator.jungleTile;
    }
    public Tilemap getTerrainTilemap()
    {
        return this.terrainTilemap;
    }
    /// <summary>
    /// Генерирует ландшафт на основе карт высоты, температуры и влажности.
    /// </summary>
    public void GenerateTerrain(int typeRegionIndex=-1)
    {
        for (int x = -20; x < width+20; x++)
        {
            for (int y = -20; y < height+20; y++)
            {
                // Проверка, является ли клетка граничной

                if (IsBorderCell(x, y))
                {
                    float heightValue = mapGen.heightMap[50-x%50, 50-y%50];
                    TileBase tile = GetBorderTile(x,y, heightValue);
                    terrainTilemap.SetTile(new Vector3Int(x, y, 0), tile);
                }
                else
                {
                    float heightValue = mapGen.heightMap[x, y];
                    float temperatureValue = mapGen.temperatureMap[x, y];
                    float moistureValue = mapGen.moistureMap[x, y];
                    int regionIndex = mapGen.regionMap[x, y];
                    TileBase tile = GetTileForRegion(regionIndex, x, y, heightValue, temperatureValue, moistureValue, typeRegionIndex);
                    terrainTilemap.SetTile(new Vector3Int(x, y, 0), tile);
                }
     
                
            }
        }
    }

    /// <summary>
    /// Проверяет, является ли клетка граничной.
    /// </summary>
    private bool IsBorderCell(int x, int y)
    {
        return x < 0 || x >= width || y < 0 || y >= height;
    }

    /// <summary>
    /// Возвращает тайл для граничной клетки.
    /// </summary>
    private TileBase GetBorderTile(int x, int y, float heightValue)
    {
        if (x < -10 || x >= width + 10 || y < -10 || y >= height + 10) return waterTile;

        if (heightValue < 0.25f) return waterTile; // Океан или море
        else  return sandTile; // Берег
 
    }

    /// <summary>
    /// Возвращает тайл для указанного региона с учётом типа генерации ландшафта.
    /// </summary>
    private TileBase GetTileForRegion(int regionIndex, int x, int y, float heightValue, float temperatureValue, float moistureValue, int typeRegionIndex)
    {
        switch (typeRegionIndex)
        {
            case 0: // Джунгли-режим: везде, где возможно — джунгли
                switch (regionIndex)
                {
                    case 0: return GetJungleVersionOfRegion(x, y, heightValue, moistureValue, GetColdRegionTile);
                    case 1: return GetJungleVersionOfRegion(x, y, heightValue, moistureValue, GetTemperateRegionTile);
                    case 2: return GetJungleVersionOfRegion(x, y, heightValue, moistureValue, GetHotRegionTile);
                    case 3: return GetMountainousRegionTile(x, y, heightValue);
                    default: return waterTile;
                }

            case 1: // Пустыня-режим: максимум пустыни
                switch (regionIndex)
                {
                    case 0: return GetDesertVersionOfRegion(x, y, heightValue, moistureValue, GetColdRegionTile);
                    case 1: return GetDesertVersionOfRegion(x, y, heightValue, moistureValue, GetTemperateRegionTile);
                    case 2: return GetDesertVersionOfRegion(x, y, heightValue, moistureValue, GetHotRegionTile);
                    case 3: return GetMountainousRegionTile(x, y, heightValue);
                    default: return waterTile;
                }

            case 2:
            default:
                switch (regionIndex)
                {
                    case 0: return GetColdRegionTile(x, y, heightValue, moistureValue);
                    case 1: return GetTemperateRegionTile(x, y, heightValue, moistureValue);
                    case 2: return GetHotRegionTile(x, y, heightValue, moistureValue);
                    case 3: return GetMountainousRegionTile(x, y, heightValue);
                    default: return waterTile;
                }
        }
    }

    /// <summary>
    /// Возвращает тайл для холодного региона.
    /// </summary>
    private TileBase GetColdRegionTile(int x, int y, float heightValue, float moistureValue)
    {
        if (heightValue < 0.2f) return waterTile; // Океан или море
        if (heightValue < 0.25f) return sandTile; // Берег
        return moistureValue < 0.4f ? grassTile : swampTile; // Степь или болото
    }

    /// <summary>
    /// Возвращает тайл для умеренного региона.
    /// </summary>
    private TileBase GetTemperateRegionTile(int x, int y, float heightValue, float moistureValue)
    {
        if (heightValue < 0.2f) return waterTile; // Океан или море
        if (heightValue < 0.25f) return sandTile; // Берег

        if (moistureValue < 0.3f)
        {
            return grassTile; // Степь
        }
        else if (moistureValue < 0.7f)
        {
            if (!IsNearDesert(x, y))
            {
                return forestTile; // Лес
            }
            else
            {
                return grassTile; // Степь
            }
        }
        else
        {
            if (!IsNearDesert(x, y) || !IsNearSteppe(x, y))
            {
                return forestTile; // TODO: Джунгли
            }
            else
            {
                return grassTile; // Степь
            }
        }
    }

    /// <summary>
    /// Возвращает тайл для жаркого региона.
    /// </summary>
    private TileBase GetHotRegionTile(int x, int y, float heightValue, float moistureValue)
    {
        if (heightValue < 0.2f) return waterTile; // Океан или море
        if (heightValue < 0.25f) return sandTile; // Берег

        if (moistureValue < 0.2f)
        {
            return IsValidForDesert(x, y) ? grassTile : grassTile; // TODO: Пустыня или степь
        }
        else
        {
            return IsNearDesert(x, y) ? grassTile : forestTile; // TODO: Джунгли или степь
        }
    }

    /// <summary>
    /// Возвращает тайл для гористого региона.
    /// </summary>
    private TileBase GetMountainousRegionTile(int x, int y, float heightValue)
    {
        if (heightValue < 0.2f) return waterTile; // Океан или море
        if (heightValue < 0.25f) return sandTile; // Берег
        return heightValue > 0.6f ? rockTile : grassTile; // Горы или трава
    }

    /// <summary>
    /// Проверяет, находится ли ячейка рядом с водой.
    /// </summary>
    private bool IsNearWater(int x, int y)
    {
        return CheckNeighbors(x, y, IsWater);
    }

    /// <summary>
    /// Проверяет, находится ли ячейка рядом с пустыней.
    /// </summary>
    private bool IsNearDesert(int x, int y)
    {
        return CheckNeighbors(x, y, IsDesert);
    }

    /// <summary>
    /// Проверяет, находится ли ячейка рядом со степью.
    /// </summary>
    private bool IsNearSteppe(int x, int y)
    {
        return CheckNeighbors(x, y, IsSteppe);
    }

    /// <summary>
    /// Универсальный метод проверки соседних клеток.
    /// </summary>
    private bool CheckNeighbors(int x, int y, System.Func<int, int, bool> condition)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                int nx = x + dx;
                int ny = y + dy;
                if (nx >= 0 && nx < width && ny >= 0 && ny < height && condition(nx, ny))
                {
                    return true;
                }
            }
        }
        return false;
    }

    /// <summary>
    /// Проверяет, является ли клетка водой.
    /// </summary>
    private bool IsWater(int x, int y) => mapGen.heightMap[x, y] < 0.2f;

    /// <summary>
    /// Проверяет, является ли клетка пустыней.
    /// </summary>
    private bool IsDesert(int x, int y) => mapGen.moistureMap[x, y] < 0.2f && mapGen.heightMap[x, y] >= 0.3f && mapGen.heightMap[x, y] <= 0.6f;

    /// <summary>
    /// Проверяет, является ли клетка степью.
    /// </summary>
    private bool IsSteppe(int x, int y) => mapGen.moistureMap[x, y] < 0.3f && mapGen.heightMap[x, y] >= 0.3f && mapGen.heightMap[x, y] <= 0.6f;

    /// <summary>
    /// Проверяет, подходит ли клетка для генерации пустыни.
    /// </summary>
    private bool IsValidForDesert(int x, int y)
    {
        return !CheckNeighbors(x, y, (nx, ny) => IsForest(nx, ny) || IsWater(nx, ny));
    }

    /// <summary>
    /// Проверяет, является ли клетка лесом.
    /// </summary>
    private bool IsForest(int x, int y) => mapGen.moistureMap[x, y] >= 0.3f && mapGen.moistureMap[x, y] < 0.7f && mapGen.heightMap[x, y] >= 0.3f && mapGen.heightMap[x, y] <= 0.6f;

    private TileBase GetJungleVersionOfRegion(int x, int y, float heightValue, float moistureValue, System.Func<int, int, float, float, TileBase> fallback)
    {
        if (heightValue < 0.2f) return waterTile;
        if (heightValue < 0.25f) return sandTile;

        // Джунгли вместо леса/степи/болота при достаточной влажности
        if (moistureValue >= 0.5f)
            return jungleTile;

        // Можно усилить: даже при средней влажности — джунгли
        if (moistureValue >= 0.3f)
            return jungleTile;

        // Иначе — базовое поведение (на случай крайних случаев)
        return fallback(x, y, heightValue, moistureValue);
    }

    private TileBase GetDesertVersionOfRegion(int x, int y, float heightValue, float moistureValue, System.Func<int, int, float, float, TileBase> fallback)
    {
        if (heightValue < 0.2f) return waterTile;
        if (heightValue < 0.25f) return sandTile;

        // Сухие зоны → пустыня
        if (moistureValue < 0.3f)
            return desertTile;

        // Даже умеренно сухие зоны → пустыня с вероятностью или всегда
        if (moistureValue < 0.45f)
            return desertTile;

        // Иначе — базовое поведение
        return fallback(x, y, heightValue, moistureValue);
    }
}