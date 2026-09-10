using UnityEngine;

public class WorldContext 
{
    public float[,] HeightMap { get; set; }
    public float[,] MoistureMap { get; set; }
    public int[,] LayerMap { get; set; } // Индекс слоя в каждой клетке
    public string[,] PlacedMap { get; set; } // Карта размещённых объектов

    public int Size => HeightMap.GetLength(0);

    public void Initialize(float[,] heightMap, float[,] moistureMap, int[,] layerMap)
    {
        HeightMap = heightMap;
        MoistureMap = moistureMap;
        LayerMap = layerMap;
        PlacedMap = new string[Size, Size];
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
