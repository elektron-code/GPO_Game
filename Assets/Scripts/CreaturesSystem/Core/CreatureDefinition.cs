using UnityEngine;

/// <summary>
/// Конфигурация конкретного типа существа.
///
/// Содержит только данные, которые определяют базовые характеристики
/// существа. Runtime-состояние и логика поведения здесь не хранятся.
///
/// ScriptableObject позволяет создавать разные типы существ
/// непосредственно в Unity Editor без создания отдельных классов.
/// Например, WolfDefinition и BearDefinition могут использовать
/// один и тот же код Creature, но иметь разные значения параметров.
/// </summary>
[CreateAssetMenu(
    fileName = "CreatureDefinition",
    menuName = "Creatures/Creature Definition")]
public class CreatureDefinition : ScriptableObject
{
    [Header("Параметры передвижения")]
    [SerializeField]
    private float _movementSpeed = 2f;

    [Header("Параметры состояний")]
    [SerializeField]
    private float _chaseDistance = 5f;

    [SerializeField]
    private float _patrolDistance = 3f;

    [SerializeField]
    private float _idleDuration = 2f;

    [SerializeField, Min(0f)]
    private float _fleeDistance = 5f;

    [Header("Параметры восприятия")]
    [SerializeField, Min(0.1f)]
    private float _sightRadius = 5f;

    [SerializeField, Range(0f, 360f)]
    private float _sightAngle = 90f;

    [Header("Диапазоны характеристик личности")]
    [SerializeField, Range(0f, 1f)]
    private float _aggressionMin = 0.2f;

    [SerializeField, Range(0f, 1f)]
    private float _aggressionMax = 0.9f;

    [SerializeField, Range(0f, 1f)]
    private float _fearfulnessMin = 0.1f;

    [SerializeField, Range(0f, 1f)]
    private float _fearfulnessMax = 0.7f;

    [SerializeField, Range(0f, 1f)]
    private float _curiosityMin = 0.3f;

    [SerializeField, Range(0f, 1f)]
    private float _curiosityMax = 0.8f;

    [Header("Параметры атаки")]
    [SerializeField, Min(0.1f)]
    private float _attackDistance = 1.5f;

    [SerializeField, Min(0.01f)]
    private float _attackSpeed = 1f;

    [SerializeField, Range(0f, 360f)]
    private float _attackAngle = 90f;

    [SerializeField, Min(0f)]
    private float _attackDamage = 10f;

    public float FleeDistance => _fleeDistance;

    public float SightRadius => _sightRadius;
    public float SightAngle => _sightAngle;

    public float MovementSpeed => _movementSpeed;
    public float ChaseDistance => _chaseDistance;
    public float PatrolDistance => _patrolDistance;
    public float IdleDuration => _idleDuration;

    public float AggressionMin => _aggressionMin;
    public float AggressionMax => _aggressionMax;

    public float FearfulnessMin => _fearfulnessMin;
    public float FearfulnessMax => _fearfulnessMax;

    public float CuriosityMin => _curiosityMin;
    public float CuriosityMax => _curiosityMax;

    public float AttackDistance => _attackDistance;
    public float AttackSpeed => _attackSpeed;
    public float AttackAngle => _attackAngle;
    public float AttackDamage => _attackDamage;
}
