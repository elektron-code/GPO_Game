/// <summary>
/// Набор зависимостей и данных, необходимых состояниям существа.
///
/// Состояния получают контекст вместо большого количества отдельных
/// зависимостей. Это упрощает их создание и позволяет централизованно
/// расширять набор доступных систем.
///
/// По мере развития AI сюда могут быть добавлены, например,
/// Perception, Memory, Relations или другие необходимые сервисы.
/// </summary>
public class CreatureStateContext
{
    public Creature Creature { get; }
    public CreatureDefinition Definition { get; }
    public ICreatureMovement Movement { get; }
    public ICreatureTargetProvider TargetProvider { get; }

    public CreatureStateContext(
        Creature creature,
        CreatureDefinition definition,
        ICreatureMovement movement,
        ICreatureTargetProvider targetProvider)
    {
        Creature = creature;
        Definition = definition;
        Movement = movement;
        TargetProvider = targetProvider;
    }
}