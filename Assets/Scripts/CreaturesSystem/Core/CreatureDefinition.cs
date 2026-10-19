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

    [Header("Параметры восприятия")]
    [SerializeField, Min(0.1f)]
    private float _sightRadius = 5f;

    [SerializeField, Range(0f, 360f)]
    private float _sightAngle = 90f;

    public float SightRadius => _sightRadius;
    public float SightAngle => _sightAngle;

    public float MovementSpeed => _movementSpeed;
    public float ChaseDistance => _chaseDistance;
    public float PatrolDistance => _patrolDistance;
    public float IdleDuration => _idleDuration;
}