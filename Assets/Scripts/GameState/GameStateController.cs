using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Управляет переключением состояния игры (путешествие по миру, меню, диалог и пр.).
/// Переключает схему управления.
/// </summary>
public class GameStateController : IGameStateController
{
    private readonly IGameInput _gameInput;

    private Dictionary<GameState, string> _stateActionMaps = new()
    {
        { GameState.Exploring, "Player" },
        { GameState.MainMenu, "MainMenu" },
        { GameState.Inventory, "Inventory" },
        { GameState.Map, "Map" },
        { GameState.InGameMenu, "InGameMenu" },
        { GameState.Dialogue, "Dialogue" },
        { GameState.QuestBoard, "QuestBoard" },
    };

    // Instance временно - для обратной совместимости. После перехода всех систем на DI - удалить.
    public static GameStateController Instance;

    public GameState CurrentState { get; private set; }

    public GameStateController(IGameInput gameInput)
    {
        _gameInput = gameInput;

        // Первое состояние игры - главное меню
        SwitchState(GameState.MainMenu);

        // Временно
        Instance = this;
    }
    
    public void SwitchState(GameState state)
    {
        _gameInput.SwitchActionMap(_stateActionMaps[state]);
        CurrentState = state;

        if (state == GameState.Exploring || state == GameState.MainMenu || state == GameState.Inventory)
        {
            Time.timeScale = 1.0f;
        }
        else
        {                   
            Time.timeScale = 0.0f; //Останавливаем время если не в игре (пауза, инвентарь и т.д.)
        }

        Debug.Log("State changed: " + state.ToString());
    }
}
