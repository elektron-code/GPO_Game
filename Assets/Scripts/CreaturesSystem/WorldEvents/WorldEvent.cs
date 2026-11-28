/// <summary>
/// Содержит информацию о событии, произошедшем между сущностями.
/// </summary>
public class WorldEvent
{
    /// <summary>
    /// Тип произошедшего события.
    /// </summary>
    public WorldEventType Type { get; }

    /// <summary>
    /// Сущность, совершившая действие.
    /// </summary>
    public Entity Actor { get; }

    /// <summary>
    /// Сущность, на которую было направлено действие.
    /// </summary>
    public Entity Target { get; }

    /// <summary>
    /// Создаёт новое событие игрового мира.
    /// </summary>
    public WorldEvent(
        WorldEventType type,
        Entity actor,
        Entity target)
    {
        Type = type;
        Actor = actor;
        Target = target;
    }
}