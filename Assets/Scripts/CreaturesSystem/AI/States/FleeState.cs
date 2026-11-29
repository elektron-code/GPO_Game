using UnityEngine;

/// <summary>
/// Состояние побега от текущей угрозы.
///
/// При входе выбирает достижимую точку в направлении,
/// противоположном положению угрозы, и перемещается к ней.
/// </summary>
public class FleeState : ICreatureState
{
    private const int MaxAttempts = 8;
    private const float AngleStep = 45f;
    private const float MinDirectionSqrMagnitude = 0.001f;

    private readonly CreatureStateContext _context;

    private Vector2 _fleeTarget;

    public string Id => "flee";

    /// <summary>
    /// Побег завершается только после достижения выбранной точки.
    /// </summary>
    public bool IsFinished =>
        _context.Navigation.HasReachedDestination;

    /// <summary>
    /// Создаёт состояние побега.
    /// </summary>
    public FleeState(CreatureStateContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Выбирает точку побега и устанавливает её как цель навигации.
    /// </summary>
    public void Enter()
    {
        _context.Movement.Stop();
        _context.Navigation.Stop();

        if (_context.TargetProvider == null ||
            !_context.TargetProvider.HasTarget)
        {
            return;
        }

        _fleeTarget = FindFleeTarget();

        _context.Navigation.SetDestination(_fleeTarget);
    }

    /// <summary>
    /// Перемещает существо по построенному маршруту к точке побега.
    /// </summary>
    public void Tick(float deltaTime)
    {
        if (_context.Navigation.IsPathPending)
            return;

        if (_context.Navigation.HasReachedDestination)
        {
            _context.Movement.Stop();
            return;
        }

        Vector2 direction = _context.Navigation.Direction;

        if (direction.sqrMagnitude <= MinDirectionSqrMagnitude)
        {
            _context.Movement.Stop();
            return;
        }

        _context.Movement.Move(direction);
        _context.Facing.SetDirection(direction);
    }

    /// <summary>
    /// Останавливает движение и навигацию при выходе из состояния.
    /// </summary>
    public void Exit()
    {
        _context.Navigation.Stop();
        _context.Movement.Stop();
    }

    /// <summary>
    /// Ищет достижимую точку в направлении от угрозы.
    /// </summary>
    private Vector2 FindFleeTarget()
    {
        Vector2 currentPosition = _context.Movement.Position;

        Vector2 direction =
            currentPosition - _context.TargetProvider.TargetPosition;

        if (direction.sqrMagnitude <= MinDirectionSqrMagnitude)
            direction = Random.insideUnitCircle.normalized;
        else
            direction.Normalize();

        for (int i = 0; i < MaxAttempts; i++)
        {
            float angle = i == 0
                ? 0f
                : ((i + 1) / 2) * AngleStep *
                  (i % 2 == 1 ? 1f : -1f);

            Vector2 candidateDirection =
                Quaternion.Euler(0f, 0f, angle) * direction;

            Vector2 candidate =
                currentPosition +
                candidateDirection * _context.Definition.FleeDistance;

            if (_context.Navigation.IsReachable(candidate))
                return candidate;
        }

        return currentPosition;
    }
}
