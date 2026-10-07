using System;
using System.Collections.Generic;
using UnityEngine;

public class WorldContext
{
    public float[,] HeightMap { get; set; }
    public float[,] MoistureMap { get; set; }
    public int[,] LayerMap { get; set; } // Индекс слоя в каждой клетке
    public string[,] PlacedMap { get; set; } // Карта размещённых объектов

    /// <summary>
    /// Слои в порядке, соответствующем индексам в LayerMap.
    /// </summary>
    public IReadOnlyList<LayerData> Layers { get; private set; }

    /// <summary>
    /// Grid, на котором нарисован мир (для перевода мировых координат в клетки).
    /// </summary>
    public Grid Grid { get; private set; }

    /// <summary>
    /// Вызывается, когда мир полностью сгенерирован (включая размещение объектов).
    /// </summary>
    public event Action OnWorldGenerated;

    public bool IsInitialized => HeightMap != null;

    public int Size => HeightMap.GetLength(0);

    public void Initialize(float[,] heightMap, float[,] moistureMap, int[,] layerMap,
        IReadOnlyList<LayerData> layers = null, Grid grid = null)
    {
        HeightMap = heightMap;
        MoistureMap = moistureMap;
        LayerMap = layerMap;
        Layers = layers;
        Grid = grid;
        PlacedMap = new string[Size, Size];
    }

    public void NotifyWorldGenerated()
    {
        OnWorldGenerated?.Invoke();
    }

    /// <summary>
    /// Переводит мировую позицию в координаты клетки (с дробной частью).
    /// </summary>
    public Vector2 WorldToCell(Vector3 worldPosition)
    {
        if (Grid == null) return worldPosition;

        Vector3 local = Grid.transform.InverseTransformPoint(worldPosition);
        Vector3 cellSize = Grid.cellSize;
        return new Vector2(local.x / cellSize.x, local.y / cellSize.y);
    }

    public bool IsWithinBounds(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < Size && pos.y >= 0 && pos.y < Size;
    }

    public bool IsWithinBounds(Vector2Int pos, Vector2Int size)
    {
        return pos.x >= 0 && pos.x + size.x <= Size &&
               pos.y >= 0 && pos.y + size.y <= Size;
    }

    public float GetHeight(Vector2Int pos)
    {
        if (!IsWithinBounds(pos)) return 0f;
        return HeightMap[pos.x, pos.y];
    }

    public float GetMoisture(Vector2Int pos)
    {
        if (!IsWithinBounds(pos)) return 0f;
        return MoistureMap[pos.x, pos.y];
    }

    public int GetLayer(Vector2Int pos)
    {
        if (!IsWithinBounds(pos)) return -1;
        return LayerMap[pos.x, pos.y];
    }

    public bool IsOccupied(Vector2Int pos, Vector2Int size)
    {
        for (int x = pos.x; x < pos.x + size.x; x++)
        {
            for (int y = pos.y; y < pos.y + size.y; y++)
            {
                if (!IsWithinBounds(new Vector2Int(x, y))) return true;
                if (!string.IsNullOrEmpty(PlacedMap[x, y])) return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Вызывается при размещении объекта в мире для сохранения информации об этом.
    /// </summary>
    /// <param name="pos"></param>
    /// <param name="objectId"></param>
    public void MarkOccupied(Vector2Int pos, string objectId)
    {
        if (!IsWithinBounds(pos)) return;

        PlacedMap[pos.x, pos.y] = objectId;
    }

    /// <summary>
    /// Вызывается при уничтожении объекта в мире в заданной точке для сохранения информации об этом.
    /// </summary>
    /// <param name="pos"></param>
    public void MarkUnoccupied(Vector2Int pos)
    {
        if (!IsWithinBounds(pos)) return;

        PlacedMap[pos.x, pos.y] = "";
    }
}
