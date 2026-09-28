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

    private CreatureBrain _brain;

    private void Awake()
    {
        Initialize();
    }

    private void Update()
    {
        _brain?.Tick(Time.deltaTime);
    }

    private void OnDestroy()
    {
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

        _targetProvider = GetComponent<ICreatureTargetProvider>();

        _visual = GetComponent<CreatureVisual>();

        _faceDirection = GetComponent<IFacing>();

        if (_movement == null)
        {
            Debug.LogError($"Creature {name} has no ICreatureMovement.", this);

            return;
        }

        _movement.Initialize(_definition.MovementSpeed);

        CreatureStateContext context = 
            new CreatureStateContext(this, _definition, _movement, _faceDirection, _targetProvider);

        CreatureBehaviorBuilder builder = new CreatureBehaviorBuilder();

        _brain = builder.Build(_behaviorDefinition, context);

        _visual?.Initialize(_brain.StateMachine, _faceDirection);
    }
}