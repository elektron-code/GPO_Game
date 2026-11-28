using UnityEngine;

/// <summary>
/// Представляет воспоминание о событии, связанном с определённым тегом сущности.
/// </summary>
public class MemoryEntry
{
    /// <summary>
    /// Тег сущности, к которой относится воспоминание.
    /// </summary>
    public EntityTag Tag { get; }

    /// <summary>
    /// Начальное влияние воспоминания на отношение.
    /// </summary>
    public float Importance { get; }

    /// <summary>
    /// Время создания воспоминания.
    /// </summary>
    public float Timestamp { get; }

    /// <summary>
    /// Время жизни воспоминания в секундах.
    /// </summary>
    public float Lifetime { get; }

    /// <summary>
    /// Создаёт новую запись памяти.
    /// </summary>
    public MemoryEntry(
        EntityTag tag,
        float importance,
        float timestamp,
        float lifetime)
    {
        Tag = tag;
        Importance = importance;
        Timestamp = timestamp;
        Lifetime = lifetime;
    }

    /// <summary>
    /// Возвращает актуальное влияние воспоминания с учётом его возраста.
    /// </summary>
    /// <param name="currentTime">Текущее игровое время.</param>
    /// <returns>Текущая значимость воспоминания.</returns>
    public float GetCurrentImportance(float currentTime)
    {
        if (Lifetime <= 0f)
            return 0f;

        float age = Mathf.Max(0f, currentTime - Timestamp);

        if (age >= Lifetime)
            return 0f;

        float remainingLifetime = 1f - age / Lifetime;

        return Importance * remainingLifetime;
    }

    /// <summary>
    /// Проверяет, истёк ли срок жизни воспоминания.
    /// </summary>
    /// <param name="currentTime">Текущее игровое время.</param>
    public bool IsExpired(float currentTime)
    {
        return Lifetime <= 0f || currentTime - Timestamp >= Lifetime;
    }
}