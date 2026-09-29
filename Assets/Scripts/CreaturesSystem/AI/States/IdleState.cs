/// <summary>
/// Состояние бездействия.
///
/// Существо остаётся на месте заданное время, после чего состояние
/// сообщает через HasFinished, что оно завершило свою локальную задачу.
///
/// IdleState не решает, какое состояние должно быть следующим.
/// Это определяется системой переходов/принятия решений.
/// </summary>
public class IdleState : ICreatureState
{
    public string Id => "idle";
    private readonly CreatureStateContext _context;
    private float _remainingTime;

    public bool HasFinished => _remainingTime <= 0f;

    public IdleState(CreatureStateContext context)
    {
        _context = context;
    }

    public void Enter()
    {
        _remainingTime = _context.Definition.IdleDuration;
        _context.Navigation.Stop();
        _context.Movement.Stop();
    }

    public void Tick(float deltaTime)
    {
        _remainingTime -= deltaTime;
    }

    public void Exit()
    {
    }
}
