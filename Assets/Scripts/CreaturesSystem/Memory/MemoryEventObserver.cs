
using System;
using System.Collections.Generic;

/// <summary>
/// Отслеживает события игрового мира и сохраняет значимые
/// для существа события в его индивидуальной памяти.
/// </summary>
public class MemoryEventObserver
{
    private readonly Entity _observer;
    private readonly IPerception _perception;
    private readonly RelationshipResolver _relationshipResolver;
    private readonly CreatureMemory _memory;

    private readonly Dictionary<WorldEventType, MemoryEventDefinition>
        _eventDefinitions = new();

    private bool _isEnabled;

    /// <summary>
    /// Создаёт наблюдателя событий для конкретного существа.
    /// </summary>
    public MemoryEventObserver(
        Entity observer,
        IPerception perception,
        RelationshipResolver relationshipResolver,
        CreatureMemory memory,
        IReadOnlyList<MemoryEventDefinition> eventDefinitions)
    {
        _observer = observer ??
            throw new ArgumentNullException(nameof(observer));

        _perception = perception ??
            throw new ArgumentNullException(nameof(perception));

        _relationshipResolver = relationshipResolver ??
            throw new ArgumentNullException(nameof(relationshipResolver));

        _memory = memory ??
            throw new ArgumentNullException(nameof(memory));

        InitializeDefinitions(eventDefinitions);
    }

    /// <summary>
    /// Подписывается на события игрового мира.
    /// Повторная подписка не выполняется.
    /// </summary>
    public void Enable()
    {
        if (_isEnabled)
            return;

        WorldEventSystem.EventRaised += HandleEvent;
        _isEnabled = true;
    }

    /// <summary>
    /// Отписывается от событий игрового мира.
    /// </summary>
    public void Disable()
    {
        if (!_isEnabled)
            return;

        WorldEventSystem.EventRaised -= HandleEvent;
        _isEnabled = false;
    }

    /// <summary>
    /// Создаёт словарь настроек событий по их типам.
    /// </summary>
    private void InitializeDefinitions(
        IReadOnlyList<MemoryEventDefinition> definitions)
    {
        if (definitions == null)
            return;

        foreach (MemoryEventDefinition definition in definitions)
        {
            if (definition == null)
                continue;

            if (_eventDefinitions.ContainsKey(definition.EventType))
            {
                throw new InvalidOperationException(
                    $"Duplicate MemoryEventDefinition for event " +
                    $"{definition.EventType}.");
            }

            _eventDefinitions.Add(
                definition.EventType,
                definition);
        }
    }

    /// <summary>
    /// Обрабатывает событие игрового мира.
    /// </summary>
    private void HandleEvent(WorldEvent worldEvent)
    {
        if (worldEvent == null ||
            worldEvent.Actor == null ||
            worldEvent.Target == null)
        {
            return;
        }

        // Не запоминаем собственные действия.
        if (worldEvent.Actor == _observer)
            return;

        // Событие должно иметь настроенное влияние на память.
        if (!_eventDefinitions.TryGetValue(
                worldEvent.Type,
                out MemoryEventDefinition definition))
        {
            return;
        }

        // Проверяем, относится ли цель события к наблюдателю
        // или является его союзником.
        bool targetIsObserver = worldEvent.Target == _observer;

        if (!targetIsObserver &&
            _relationshipResolver.GetRelation(worldEvent.Target)
                != Relation.Ally)
        {
            return;
        }

        // Действующее лицо должно восприниматься наблюдателем.
        if (!_perception.IsPerceived(worldEvent.Actor))
            return;

        // Если событие произошло с союзником, наблюдатель
        // должен воспринимать и самого союзника.
        if (!targetIsObserver &&
            !_perception.IsPerceived(worldEvent.Target))
        {
            return;
        }

        RememberActor(worldEvent.Actor, definition);
    }

    /// <summary>
    /// Сохраняет воспоминание о действующем лице
    /// для каждого его семантического тега.
    /// </summary>
    private void RememberActor(
        Entity actor,
        MemoryEventDefinition definition)
    {
        foreach (EntityTag tag in actor.Tags)
        {
            _memory.AddMemory(
                tag,
                definition.RelationshipImpact,
                definition.LifeTime);
        }
    }
}
