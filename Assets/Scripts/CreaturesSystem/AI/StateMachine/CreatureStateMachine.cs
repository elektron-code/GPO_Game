using System;

/// <summary>
/// Выполняет жизненный цикл текущего состояния существа.
///
/// Машина состояний не знает о конкретных состояниях и не содержит
/// правил переходов между ними. Она отвечает только за смену текущего
/// состояния и вызов Enter, Tick и Exit.
///
/// Благодаря этому добавление новых состояний не требует изменения
/// самой State Machine.
/// </summary>
public class CreatureStateMachine
{
    private ICreatureState _currentState;

    public ICreatureState CurrentState => _currentState;

    public event Action<string, string> OnStateChanged;

    /// <summary>
    /// Переключает текущее состояние.
    ///
    /// Сначала завершается старое состояние, затем запускается новое.
    /// ReferenceEquals предотвращает повторный вход в уже активное состояние.
    /// </summary>
    public void ChangeState(ICreatureState newState)
    {
        if (ReferenceEquals(_currentState, newState))
            return;

        string previousStateId = _currentState?.Id;

        _currentState?.Exit();

        _currentState = newState;

        _currentState?.Enter();

        string currentStateId = _currentState?.Id;

        OnStateChanged?.Invoke(previousStateId, currentStateId);
    }

    /// <summary>
    /// Передаёт состояние времени текущего игрового кадра.
    /// </summary>
    public void Tick(float deltaTime)
    {
        _currentState?.Tick(deltaTime);
    }

    /// <summary>
    /// Завершает текущее состояние и очищает State Machine.
    /// Используется при уничтожении или отключении AI.
    /// </summary>
    public void Stop()
    {
        if (_currentState == null)
            return;

        _currentState.Exit();

        string previousStateId = _currentState.Id;

        _currentState = null;

        OnStateChanged?.Invoke( previousStateId, null);
    }
}
