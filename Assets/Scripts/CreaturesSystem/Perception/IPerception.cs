using System.Collections.Generic;

/// <summary>
/// Определяет, какие сущности воспринимает существо.
/// </summary>
public interface IPerception
{
    /// <summary>
    /// Список сущностей, обнаруженных системой восприятия.
    /// </summary>
    IReadOnlyList<PerceivedEntity> Entities { get; }

    /// <summary>
    /// Проверяет, воспринимает ли существо указанную сущность.
    /// </summary>
    bool IsPerceived(Entity entity);

    /// <summary>
    /// Обновляет информацию о воспринимаемых сущностях.
    /// </summary>
    void Tick();
}