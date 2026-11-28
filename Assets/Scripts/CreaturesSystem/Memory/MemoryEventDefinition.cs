using UnityEngine;

/// <summary>
/// Описывает влияние события на отношение существа к другим сущностям.
/// </summary>
[CreateAssetMenu(
    fileName = "MemoryEvent",
    menuName = "Creatures/Memory/Event")]
public class MemoryEventDefinition : ScriptableObject
{
    [SerializeField]
    private WorldEventType _eventType;

    [SerializeField]
    private float _relationshipImpact;

    [SerializeField]
    private float _lifeTime;

    /// <summary>
    /// Тип события, к которому относится определение.
    /// </summary>
    public WorldEventType EventType => _eventType;

    /// <summary>
    /// Начальное влияние события на отношение.
    /// Положительное значение улучшает отношение, отрицательное ухудшает.
    /// </summary>
    public float RelationshipImpact => _relationshipImpact;

    /// <summary>
    /// Время, за которое значимость воспоминания уменьшается полностью.
    /// </summary>
    public float LifeTime => _lifeTime;
}