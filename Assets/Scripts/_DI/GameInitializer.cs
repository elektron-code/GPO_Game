using UnityEngine;
using VContainer;

/// <summary>
/// Временный класс для создания объектов через DI-контейнер.
/// </summary>
public class GameInitializer : MonoBehaviour
{
    [Inject]
    private IGameInput _gameInput;

    [Inject]
    private IGameStateController _gameStateController;

    private void Start()
    {
       
    }
}