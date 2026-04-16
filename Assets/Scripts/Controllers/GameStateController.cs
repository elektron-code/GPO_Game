using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Управляет переключением состояния игры (путешествие по миру, меню, диалог и пр.).
/// Переключает схему управления.
/// </summary>
public class GameStateController : MonoBehaviour
{
    public static GameStateController Instance { get; private set; }

    public GameState CurrentState { get; private set; }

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

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        // Инициализация компонентов
        Instance = this;
        SwitchState(GameState.Exploring);
    }

    public void SwitchState(GameState state)
    {
        GameInput.Instance.SwitchActionMap(_stateActionMaps[state]);
        CurrentState = state;
        if (_stateActionMaps[state] == "Player")
        {
            Time.timeScale = 1.0f;
        }
        else
        {                   
            Time.timeScale = 0.0f; //Останавливаем время если не в игре (меню, инвентарь и т.д.)
        }
        Debug.Log("State changed: " + state.ToString());
    }
}
