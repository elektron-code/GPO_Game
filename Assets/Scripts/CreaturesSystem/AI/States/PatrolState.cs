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

    public bool HasReachedTarget =>  (_patrolTarget - _context.Movement.Position).sqrMagnitude <= 0.05f;

    public PatrolState(CreatureStateContext context)
    {
        _context = context;
    }

    public void Enter()
    {
        Vector2 currentPosition = _context.Movement.Position;

        Vector2 randomOffset = Random.insideUnitCircle * _context.Definition.PatrolDistance;

        _patrolTarget = currentPosition + randomOffset;
    }

    public void Tick(float deltaTime)
    {
        Vector2 direction = _patrolTarget - _context.Movement.Position;

        if (direction.sqrMagnitude <= 0.05f)
        {
            _context.Movement.Stop();
            return;
        }

        _context.Movement.Move(direction);

        _context.Facing.SetDirection(direction);
    }

    public void Exit()
    {
        _context.Movement.Stop();
    }

}
