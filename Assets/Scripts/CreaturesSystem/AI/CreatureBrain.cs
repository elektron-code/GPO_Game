using System.Collections.Generic;

/// <summary>
/// Управляет выполнением поведения существа.
///
/// Brain связывает граф поведения с State Machine:
/// сначала проверяет, существует ли подходящий переход из текущего
/// состояния, затем при необходимости переключает состояние и
/// передаёт ему игровой Tick.
///
/// Brain не знает конкретные состояния вроде Idle или Chase.
/// Это позволяет добавлять новые состояния и новые графы поведения
/// без изменения самого Brain.
/// </summary>
public class CreatureBrain
{
    private readonly CreatureStateMachine _stateMachine;
    private readonly IPerception _perception;
    private readonly PerceivedEnemyTargetSelector _targetSelector;

    private readonly IReadOnlyDictionary<ICreatureState, CreatureStateNode> _nodes;

    public ICreatureState CurrentState => _stateMachine.CurrentState;

    public CreatureStateMachine StateMachine => _stateMachine;

    public CreatureBrain(CreatureStateMachine stateMachine,
                        IReadOnlyDictionary<ICreatureState, CreatureStateNode> nodes,
                        IPerception perception,
                        PerceivedEnemyTargetSelector targetSelector)
    {
        _stateMachine = stateMachine;
        _nodes = nodes;
        _perception = perception;
        _targetSelector = targetSelector;
    }

    public void Tick(float deltaTime)
    {
        _perception?.Tick(); // Обновляем восприятие
        _targetSelector?.Tick();

        ICreatureState currentState = _stateMachine.CurrentState;

        if (currentState == null)
            return;

        if (_nodes.TryGetValue(currentState, out CreatureStateNode node))
        {
            ICreatureState nextState =  node.GetTriggeredTransition();

            if (nextState != null)
            {
                _stateMachine.ChangeState(nextState);
            }
        }

        _stateMachine.Tick(deltaTime);
    }

    public void Stop()
    {
        _stateMachine.Stop();
    }
}

