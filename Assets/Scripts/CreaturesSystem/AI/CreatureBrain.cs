/// <summary>
/// Координирует восприятие, выбор цели,
/// принятие решений и выполнение состояния.
/// </summary>
public class CreatureBrain
{
    private readonly CreatureStateMachine _stateMachine;
    private readonly CreatureDecisionMaker _decisionMaker;
    private readonly IPerception _perception;
    private readonly PerceivedEnemyTargetSelector _targetSelector;

    public ICreatureState CurrentState => _stateMachine.CurrentState;

    public CreatureStateMachine StateMachine => _stateMachine;

    public CreatureBrain(
        CreatureStateMachine stateMachine,
        CreatureDecisionMaker decisionMaker,
        IPerception perception,
        PerceivedEnemyTargetSelector targetSelector)
    {
        _stateMachine = stateMachine;
        _decisionMaker = decisionMaker;
        _perception = perception;
        _targetSelector = targetSelector;
    }

    public void Tick(float deltaTime)
    {
        _perception?.Tick();
        _targetSelector?.Tick();

        ICreatureState currentState = _stateMachine.CurrentState;

        if (currentState == null)
            return;

        ICreatureState nextState =
            _decisionMaker.ChooseNextState(currentState);

        if (nextState != null && nextState != currentState)
            _stateMachine.ChangeState(nextState);

        _stateMachine.Tick(deltaTime);
    }

    public void Stop()
    {
        _stateMachine.Stop();
    }
}
