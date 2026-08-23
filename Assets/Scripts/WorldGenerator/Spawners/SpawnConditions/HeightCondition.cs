using UnityEngine;

[System.Serializable]
public class HeightCondition : ISpawnCondition
{
    public string Name = "HeightCondition";

    [Tooltip("Минимальная высота (0-1)")]
    public float MinHeight = 0f;

    [Tooltip("Максимальная высота (0-1)")]
    public float MaxHeight = 1f;

    public bool CanPlace(Vector2Int position, Vector2Int size, WorldContext context)
    {
        // Проверяем все клетки, которые занимает объект
        for (int x = position.x; x < position.x + size.x; x++)
        {
            for (int y = position.y; y < position.y + size.y; y++)
            {
                float height = context.GetHeight(new Vector2Int(x, y));
                if (height < MinHeight || height > MaxHeight)
                    return false;
            }
        }
        return true;
    }
}