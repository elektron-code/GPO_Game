using UnityEngine;

/// <summary>
/// Состояние преследования цели.
///
/// Состояние отвечает только за перемещение существа к текущей цели.
/// Оно не знает, кто является целью и каким образом эта цель была выбрана.
///
/// Благодаря этому впоследствии Player, NPC, монстр или любой другой
/// объект мира могут стать целью без изменения ChaseState.
/// </summary>
public class ChaseState : ICreatureState
{
    public string Id => "chase";
    private readonly CreatureStateContext _context;
    private readonly ICreatureTargetProvider _targetProvider;

    /// <summary>
    /// Показывает, завершилось ли преследование.
    /// Сейчас завершается елси потеряна цель.
    /// </summary>
    public bool IsFinished => !_targetProvider.HasTarget;

    public ChaseState(CreatureStateContext context)
    {
        _context = context;
        _targetProvider = context.TargetProvider;
    }

    public void Enter()
    {
    }

    public void Tick(float deltaTime)
    {
        if (_targetProvider == null ||
            !_targetProvider.HasTarget)
        {
            _context.Navigation.Stop();
            _context.Movement.Stop();
            return;
        }

        _context.Navigation.SetDestination(
            _targetProvider.TargetPosition);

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
}
