using System;
using UnityEngine;

/// <summary>
/// Распространяет события, произошедшие в игровом мире.
/// </summary>
public static class WorldEventSystem
{
    /// <summary>
    /// Вызывается при возникновении события в игровом мире.
    /// </summary>
    public static event Action<WorldEvent> EventRaised;

    /// <summary>
    /// Публикует событие для всех подписчиков.
    /// </summary>
    /// <param name="worldEvent">Произошедшее событие.</param>
    public static void RaiseEvent(WorldEvent worldEvent)
    {
        if (worldEvent == null)
            return;

        EventRaised?.Invoke(worldEvent);
    }
}