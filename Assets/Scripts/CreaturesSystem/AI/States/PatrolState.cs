using UnityEngine;

/// <summary>
/// Состояние патрулирования.
///
/// При входе выбирает случайную точку в пределах заданного радиуса
/// от текущего положения и перемещает существо к ней.
/// </summary>
public class PatrolState : ICreatureState
{
    private readonly CreatureStateContext _context;

    private Vector2 _patrolTarget;

    public string Id => "patrol";

    public bool HasReachedTarget => _context.Navigation.HasReachedDestination;

    /// <summary>
    /// Показывает, достигло ли существо выбранной точки патрулирования.
    /// </summary>
    public bool IsFinished => HasReachedTarget;

    public PatrolState(CreatureStateContext context)
    {
        _context = context;
    }

    public void Enter()
    {
        _patrolTarget = FindPatrolTarget();

        _context.Navigation.SetDestination( _patrolTarget);
    }

    public void Tick(float deltaTime)
    {
        if (_context.Navigation.IsPathPending)
            return;

        if (_context.Navigation.HasReachedDestination)
        {
            _context.Movement.Stop();
            return;
        }

        Vector2 direction =
            _context.Navigation.Direction;

        if (direction.sqrMagnitude <= 0.001f)
        {
            _context.Movement.Stop();
            return;
        }

        _context.Movement.Move(direction);
        _context.Facing.SetDirection(direction);
    }

    public void Exit()
    {
        _context.Navigation.Stop();
        _context.Movement.Stop();
    }

    private Vector2 FindPatrolTarget()
    {
        Vector2 currentPosition = _context.Movement.Position;

        for (int i = 0; i < 10; i++)
        {
            Vector2 randomOffset =
                Random.insideUnitCircle *
                _context.Definition.PatrolDistance;

            Vector2 candidate = currentPosition + randomOffset;

            if (_context.Navigation.IsReachable(candidate))
                return candidate;
        }

        return currentPosition;
    }
}
