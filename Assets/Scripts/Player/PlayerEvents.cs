using UnityEngine;

/// <summary>
/// Предоставляет события игрока (спавн, смерть и т.д.).
/// </summary>
public static class PlayerEvents
{
    public static System.Action<Transform> OnPlayerSpawned;
}