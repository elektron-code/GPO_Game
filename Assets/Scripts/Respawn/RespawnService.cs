using UnityEngine;

/// <summary>
/// Предоставляет сервис для респавна игрока на сцене.
/// </summary>
public class RespawnService : MonoBehaviour, IRespawnService
{
    /// <summary>
    /// Точка респавна.
    /// </summary>
    [SerializeField]
    private Transform _respawnPoint;

    /// <summary>
    /// Возвращает точку респавна.
    /// </summary>
    /// <returns></returns>
    public Vector3 GetRespawnPosition()
    {
        if (_respawnPoint != null)
        {
            return _respawnPoint.position;
        }

        Debug.LogWarning("[RespawnService] Точка респавна не назначена! Возвращается Vector3.zero.");
        return Vector3.zero;
    }
}
