
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Описывает конфигурацию поведения конкретного типа существа.
///
/// Содержит начальное действие, доступные Utility Actions,
/// профиль отношений и настройки системы памяти.
/// Не содержит runtime-состояние.
/// </summary>
[CreateAssetMenu(
    fileName = "BehaviorDefinition",
    menuName = "Creatures/Behavior Definition")]
public class CreatureBehaviorDefinition : ScriptableObject
{
    [SerializeField]
    private UtilityActionDefinition _initialAction;

    [SerializeField]
    private RelationshipProfile _relationshipProfile;

    [SerializeField]
    private List<UtilityActionDefinition> _utilityActions = new();

    [SerializeField]
    private List<MemoryEventDefinition> _memoryEvents = new();

    /// <summary>
    /// Действие, определяющее начальное состояние существа.
    /// </summary>
    public UtilityActionDefinition InitialAction => _initialAction;

    /// <summary>
    /// Профиль отношений существа с другими сущностями.
    /// </summary>
    public RelationshipProfile RelationshipProfile => _relationshipProfile;

    /// <summary>
    /// Доступные действия Utility AI.
    /// Каждое действие определяет запускаемое runtime-состояние.
    /// </summary>
    public IReadOnlyList<UtilityActionDefinition> UtilityActions => _utilityActions;

    /// <summary>
    /// Настройки запоминаемых событий.
    /// </summary>
    public IReadOnlyList<MemoryEventDefinition> MemoryEvents => _memoryEvents;
}
