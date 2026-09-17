using System.Collections.Generic;

/// <summary>
/// Интерфейс для объектов, у которых есть сопротивления к типам урона.
/// </summary>
public interface IDamageResistant
{
    /// <summary>
    /// Получить сопротивление к типу урона (с учётом всех модификаторов).
    /// </summary>
    float GetResistance(DamageType type);

    /// <summary>
    /// Проверить, есть ли иммунитет к типу урона.
    /// </summary>
    bool IsImmune(DamageType type);

    /// <summary>
    /// Добавить временный модификатор сопротивления.
    /// </summary>
    void AddResistanceModifier(DamageType type, float value, float duration, string sourceId);

    /// <summary>
    /// Добавить постоянный модификатор сопротивления (от экипировки, навыков).
    /// </summary>
    void AddPermanentResistanceModifier(DamageType type, float value, string sourceId);

    /// <summary>
    /// Удалить модификатор сопротивления по источнику.
    /// </summary>
    void RemoveResistanceModifier(string sourceId);

    /// <summary>
    /// Получить все сопротивления в виде словаря.
    /// </summary>
    IReadOnlyDictionary<DamageType, float> GetAllResistances();

    /// <summary>
    /// Вызывается при изменении любого сопротивления.
    /// </summary>
    event System.Action<DamageType, float> OnResistanceChanged;
}
