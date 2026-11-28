using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Хранит воспоминания существа и предоставляет информацию
/// об их актуальном влиянии на отношения к тегам.
/// </summary>
public class CreatureMemory
{
    private readonly List<MemoryEntry> _entries = new();

    /// <summary>
    /// Количество сохранённых воспоминаний.
    /// </summary>
    public int Count => _entries.Count;

    /// <summary>
    /// Добавляет новое воспоминание.
    /// </summary>
    /// <param name="tag">Тег сущности, к которой относится воспоминание.</param>
    /// <param name="importance">Начальное влияние воспоминания.</param>
    /// <param name="lifetime">Время жизни воспоминания в секундах.</param>
    public void AddMemory(EntityTag tag, float importance, float lifetime)
    {
        if (lifetime <= 0f || Mathf.Approximately(importance, 0f))
            return;

        MemoryEntry entry = new MemoryEntry(
            tag,
            importance,
            Time.time,
            lifetime);

        _entries.Add(entry);
    }

    /// <summary>
    /// Возвращает суммарное актуальное влияние воспоминаний
    /// для указанного тега.
    /// </summary>
    /// <param name="tag">Тег, для которого требуется получить влияние.</param>
    /// <returns>Суммарное влияние воспоминаний.</returns>
    public float GetRelationshipImpact(EntityTag tag)
    {
        float currentTime = Time.time;
        float totalImpact = 0f;

        for (int i = _entries.Count - 1; i >= 0; i--)
        {
            MemoryEntry entry = _entries[i];

            if (entry.IsExpired(currentTime))
            {
                _entries.RemoveAt(i);
                continue;
            }

            if (entry.Tag == tag)
                totalImpact += entry.GetCurrentImportance(currentTime);
        }

        return totalImpact;
    }

    /// <summary>
    /// Удаляет все сохранённые воспоминания.
    /// </summary>
    public void Clear()
    {
        _entries.Clear();
    }
}