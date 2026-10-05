using System;
using UnityEngine;

/// <summary>
/// Описывает данные игрока для сохранения/загрузки.
/// </summary>
[Serializable]
public class PlayerSaveData
{
    /// <summary>
    /// Текущее количество здоровья.
    /// </summary>
    public float CurrentHealth { get; set; }

    /// <summary>
    /// Максимальное количество здоровья.
    /// </summary>
    public float MaxHealth { get; set; }

    /// <summary>
    /// Позиция игрока.
    /// </summary>
    public float[] Position = new float[3];
}
