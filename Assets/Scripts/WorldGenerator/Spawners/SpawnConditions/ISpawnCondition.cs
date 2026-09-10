using UnityEngine;

public interface ISpawnCondition
{
    bool CanPlace(Vector2Int position, Vector2Int size, WorldContext context);
}
