/// <summary>
/// Представляет состояние, управляемое конечным автоматом существа.
/// </summary>
public interface ICreatureState
{
    /// <summary>
    /// Уникальный идентификатор состояния.
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Показывает, завершило ли состояние своё выполнение.
    /// Завершение не означает, что состояние нельзя прервать раньше.
    /// </summary>
    bool IsFinished { get; }

    /// <summary>
    /// Вызывается при начале выполнения состояния.
    /// </summary>
    void Enter();

    /// <summary>
    /// Обновляет состояние.
    /// </summary>
    void Tick(float deltaTime);

    /// <summary>
    /// Вызывается при завершении или прерывании состояния.
    /// </summary>
    void Exit();
}