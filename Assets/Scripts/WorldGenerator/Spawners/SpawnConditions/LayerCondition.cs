using UnityEngine;

/// <summary>
/// Условие: объект может быть размещён только на указанных слоях.
/// </summary>
[System.Serializable]
public class LayerCondition : ISpawnCondition
{
    public string Name = "LayerCondition";

    [Tooltip("Индексы слоёв карты, на которых можно размещать объект")]
    public int[] AllowedLayerIndexes;

    public bool CanPlace(Vector2Int position, Vector2Int size, WorldContext context)
    {
        if (context == null || AllowedLayerIndexes == null || AllowedLayerIndexes.Length == 0)
            return false;

        // Проверяем все клетки, которые занимает объект
        for (int x = position.x; x < position.x + size.x; x++)
        {
            for (int y = position.y; y < position.y + size.y; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!context.IsWithinBounds(pos)) return false;

                int layerIndex = context.GetLayer(pos);
                if (layerIndex < 0) return false;

                // Проверяем, есть ли индекс в списке разрешённых
                bool found = false;
                foreach (int allowedIndex in AllowedLayerIndexes)
                {
                    if (layerIndex == allowedIndex)
                    {
                        found = true;
                        break;
                    }
                }
                if (!found) return false;
            }
        }
        return true;
    }
}