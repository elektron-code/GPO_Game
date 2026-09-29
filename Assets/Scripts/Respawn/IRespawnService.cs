using UnityEngine;

/// <summary>
/// Интерфейс для получения позиции возрождения игрока.
/// </summary>
public interface IRespawnService
{
    Vector3 GetRespawnPosition();
}
