using System;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Описывает данные для сохранения/загрузки.
/// </summary>
[Serializable]
public class GameData
{
    /// <summary>
    /// Данные игрока.
    /// </summary>
    public PlayerSaveData PlayerSaveData = new PlayerSaveData();

    /// <summary>
    /// Данные инвентаря.
    /// </summary>
    public List<InventorySlotData> InventorySlots = new List<InventorySlotData>();

    /// <summary>
    /// Данные предметов в мире.
    /// </summary>
    public List<WorldItemSaveData> DroppedItems = new List<WorldItemSaveData>();

    /// <summary>
    /// Данные экономики в игре.
    /// </summary>
    public EconomySaveData EconomySaveData = new EconomySaveData();

    /// <summary>
    /// Данные квестов.
    /// </summary>
    public QuestSaveData QuestSaveData = new QuestSaveData();
}
