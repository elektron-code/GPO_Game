using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Описывает данные квестов для сохранения/загрузки.
/// </summary>
[Serializable]
public class QuestSaveData
{
    /// <summary>
    /// Список активных квестов.
    /// </summary>
    public List<QuestBase> ActiveQuests;

    /// <summary>
    /// Список квестов, доступных на доске объявлений.
    /// </summary>
    public List<QuestBase> BoardAvailableQuests;
}
