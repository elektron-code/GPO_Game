using UnityEngine;
using VContainer;

public class PauseMenuEvents : MonoBehaviour
{
    [Inject] private ISceneLoader _sceneLoader;
    [Inject] private IGameStateController _gameStateController;

    public void ExitToMainMenu()
    {
        _gameStateController.SwitchState(GameState.MainMenu);

        // 3. Загружаем главное меню
        _sceneLoader.LoadScene("MainMenu", showLoadingScreen: false);
    }

    public void ExitToDesktop()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
