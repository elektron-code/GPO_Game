using System;
using UnityEngine;

/// <summary>
/// Описывает данные предметов в мире
/// для сохранения/загрузки.
/// </summary>
[Serializable]
public class WorldItemSaveData
{
    /// <summary>
    /// ID предмета.
    /// </summary>
    public string ItemId { get; set; }

    /// <summary>
    /// Количество предмета.
    /// </summary>
    public int Amount { get; set; }

    /// <summary>
    /// Координаты предмета.
    /// </summary>
    public float[] Position;
}
