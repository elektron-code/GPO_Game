using UnityEngine;

/// <summary>
/// Представляет конкретный экземпляр существа в игровом мире.
/// Собирает необходимые runtime-компоненты и запускает его поведение.
/// </summary>
public class Creature : MonoBehaviour
{
    [SerializeField]
    private CreatureDefinition _definition;

    [SerializeField]
    private CreatureBehaviorDefinition _behaviorDefinition;

    private IMovement _movement;
    private ICreatureTargetProvider _targetProvider;
    private CreatureVisual _visual;
    private IFacing _faceDirection;
    private INavigation _navigation;
    private IPerception _perception;
    private CreatureMemory _memory;
    private RelationshipResolver _relationshipResolver;
    private CreaturePersonality _personality;
    private MemoryEventObserver _memoryEventObserver;

    private CreatureBrain _brain;

    private void Awake()
    {
        Initialize();
    }

    private void Update()
    {
        _brain?.Tick(Time.deltaTime);
    }

    private void OnEnable()
    {
        _memoryEventObserver?.Enable();
    }

    private void OnDisable()
    {
        _memoryEventObserver?.Disable();
    }

    private void OnDestroy()
    {
        _brain?.Stop();

        _memoryEventObserver?.Disable();
        _brain?.Stop();
    }

    private void Initialize()
    {
        if (_definition == null)
        {
            Debug.LogError($"Creature {name} has no CreatureDefinition.", this);
            return;
        }

        if (_behaviorDefinition == null)
        {
            Debug.LogError($"Creature {name} has no BehaviorDefinition.", this);
            return;
        }

        _movement = GetComponent<IMovement>();
        _targetProvider = new EntityTargetProvider();
        _visual = GetComponent<CreatureVisual>();
        _navigation = GetComponent<INavigation>();
        _faceDirection = GetComponent<IFacing>();

        if (_movement == null)
        {
            Debug.LogError($"Creature {name} has no ICreatureMovement.", this);
            return;
        }

        if (_faceDirection == null)
        {
            Debug.LogError($"Creature {name} has no IFacing.", this);
            return;
        }

        if (_navigation == null)
        {
            Debug.LogError($"Creature {name} has no INavigation.", this);
            return;
        }

        InitializePerception();

        _movement.Initialize(_definition.MovementSpeed);
        _navigation.Initialize(_movement);

        InitializePersonality();

        _memory = new CreatureMemory();

        _relationshipResolver = new RelationshipResolver(_behaviorDefinition.RelationshipProfile, _memory);

        CreatureStateContext context = new CreatureStateContext(this,
                                                                _definition,
                                                                _personality,
                                                                _movement,
                                                                _faceDirection,
                                                                _navigation,
                                                                _targetProvider,
                                                                _perception,
                                                                _relationshipResolver);

        CreatureBehaviorBuilder builder = new CreatureBehaviorBuilder();

        _brain = builder.Build(_behaviorDefinition, context, _relationshipResolver);

        _visual?.Initialize(_brain.StateMachine, _faceDirection);

        _memoryEventObserver = new MemoryEventObserver(
                                    GetComponent<Entity>(),
                                    _perception,
                                    _relationshipResolver,
                                    _memory,
                                    _behaviorDefinition.MemoryEvents);
    }

    /// <summary>
    /// Создаёт индивидуальные характеристики личности существа
    /// на основе диапазонов, заданных в CreatureDefinition.
    /// </summary>
    private void InitializePersonality()
    {
        if (_personality != null)
            return;

        _personality = new CreaturePersonality(
            Random.Range(
                _definition.AggressionMin,
                _definition.AggressionMax),

            Random.Range(
                _definition.FearfulnessMin,
                _definition.FearfulnessMax),

            Random.Range(
                _definition.CuriosityMin,
                _definition.CuriosityMax));
    }

    private void InitializePerception()
    {
        Entity entity = GetComponent<Entity>();

        if (entity == null)
        {
            Debug.LogError($"Creature {name} has no Entity component.", this);
            return;
        }

        Sight sight = new Sight(
            transform,
            entity,
            _faceDirection,
            _definition.SightRadius,
            _definition.SightAngle);

        _perception = new CreaturePerception(sight);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (_definition == null)
            return;

        IFacing facing = GetComponent<IFacing>();

        Vector2 direction = facing != null
            ? facing.Direction
            : Vector2.zero;

        if (direction.sqrMagnitude < 0.0001f)
            direction = Vector2.down;

        direction.Normalize();

        Vector3 origin = transform.position;
        float radius = _definition.SightRadius;
        float angle = Mathf.Clamp(_definition.SightAngle, 0f, 360f);

        Gizmos.color = Color.yellow;

        if (angle >= 360f)
        {
            Gizmos.DrawWireSphere(origin, radius);
            return;
        }

        float facingAngle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        float startAngle = facingAngle - angle / 2f;
        int segments = Mathf.Max(2, Mathf.CeilToInt(angle / 5f));

        Vector3 previousPoint = origin;

        for (int i = 0; i <= segments; i++)
        {
            float currentAngle =
                startAngle + angle * i / segments;

            float radians = currentAngle * Mathf.Deg2Rad;

            Vector3 point = origin + new Vector3(
                Mathf.Cos(radians),
                Mathf.Sin(radians),
                0f) * radius;

            if (i == 0)
            {
                Gizmos.DrawLine(origin, point);
            }
            else
            {
                Gizmos.DrawLine(previousPoint, point);
            }

            previousPoint = point;
        }

        Gizmos.DrawLine(origin, previousPoint);
    }
#endif

}