using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NavMeshNavigation : MonoBehaviour, INavigation
{
    [SerializeField]
    private float _stoppingDistance = 0.1f;

    private NavMeshAgent _agent;

    private IMovement _movement;

    public bool IsPathPending => _agent.pathPending;

    public bool HasPath => _agent.hasPath;

    public bool HasReachedDestination
    {
        get
        {
            if (_agent.pathPending)
                return false;

            if (!_agent.hasPath)
                return true;

            return _agent.remainingDistance <= _stoppingDistance;
        }
    }

    public Vector2 Direction
    {
        get
        {
            Vector3 velocity = _agent.desiredVelocity;

            Vector2 direction = new Vector2(
                velocity.x,
                velocity.y);

            return direction.normalized;
        }
    }

    public void Initialize(IMovement movement)
    {
        _movement = movement;
    }

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();

        // Rigidbody2D / CreatureMovement остаются
        // единственными владельцами физического движения.
        _agent.updatePosition = false;
        _agent.updateRotation = false;

        // Для 2D NavMesh агенту достаточно двигаться
        // в плоскости XY.
        _agent.updateUpAxis = false;
    }

    private void Update()
    {
        if (_movement == null)
            return;

        Vector2 position = _movement.Position;

        _agent.nextPosition =
            new Vector3(position.x, position.y, 0f);
    }

    public bool IsReachable(Vector2 position)
    {
        Vector3 target = new Vector3(
            position.x,
            position.y,
            transform.position.z
        );

        NavMeshPath path = new NavMeshPath();

        bool pathCalculated = _agent.CalculatePath(
            target,
            path
        );

        return pathCalculated &&
               path.status == NavMeshPathStatus.PathComplete;
    }

    public bool SetDestination(Vector2 destination)
    {
        Vector3 target = new Vector3(
            destination.x,
            destination.y,
            transform.position.z);

        return _agent.SetDestination(target);
    }

    public void Stop()
    {
        _agent.ResetPath();
    }
}