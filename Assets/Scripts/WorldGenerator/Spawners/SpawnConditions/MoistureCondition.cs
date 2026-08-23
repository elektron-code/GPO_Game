using UnityEngine;

[System.Serializable]
public class MoistureCondition : ISpawnCondition
{
    public string Name = "MoistureCondition";

    [Tooltip("Минимальная влажность (включительно)")]
    public float MinMoisture = 0f;

    [Tooltip("Максимальная влажность (включительно)")]
    public float MaxMoisture = 1f;

    public bool CanPlace(Vector2Int position, Vector2Int size, WorldContext context)
    {
        if (context == null) return false;

        Vector2Int center = position + size / 2;
        float moisture = context.GetMoisture(center);
        return moisture >= MinMoisture && moisture <= MaxMoisture;
    }
}