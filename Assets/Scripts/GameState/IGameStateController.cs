public interface IGameStateController 
{
    GameState CurrentState { get; }
    void SwitchState(GameState state);
}
