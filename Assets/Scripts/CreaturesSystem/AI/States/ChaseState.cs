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

    public ChaseState(CreatureStateContext context, ICreatureTargetProvider targetProvider)
    {
        _context = context;
        _targetProvider = targetProvider;
    }

    public void Enter()
    {
    }

    public void Tick(float deltaTime)
    {
        if (_targetProvider == null || !_targetProvider.HasTarget)
        {
            _context.Movement.Stop();
            return;
        }

        Vector2 direction =  _targetProvider.TargetPosition - _context.Movement.Position;

        _context.Movement.Move(direction);
        _context.Facing.SetDirection(direction);
    }

    public void Exit()
    {
        _context.Movement.Stop();
    }
}
