/// <summary>
/// Базовый контракт состояния поведения существа.
/// </summary>
public interface ICreatureState
{
    string Id { get; }

    void Enter();

    void Tick(float deltaTime);

    void Exit();
}