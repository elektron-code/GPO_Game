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
    public CreaturePersonality Personality { get; }
    public RelationshipResolver RelationshipResolver { get; }

    public IMovement Movement { get; }
    public ICreatureTargetProvider TargetProvider { get; }
    public IFacing Facing { get; }
    public INavigation Navigation { get; }
    public IPerception Perception { get; }

    public CreatureStateContext(Creature creature,
                                CreatureDefinition definition,
                                CreaturePersonality personality,
                                IMovement movement,
                                IFacing facing,
                                INavigation navigation,
                                ICreatureTargetProvider targetProvider,
                                IPerception perception,
                                RelationshipResolver relationshipResolver)
    {
        Creature = creature;
        Definition = definition;
        Personality = personality;
        Movement = movement;
        Facing = facing;
        Navigation = navigation;
        TargetProvider = targetProvider;
        Perception = perception;
        RelationshipResolver = relationshipResolver;
    }
}