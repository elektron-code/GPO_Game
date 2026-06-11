using UnityEngine;
using VContainer;

public class MenuEventsSystem : MonoBehaviour
{
    [Inject] private ISceneLoader _sceneLoader;

    public void StartGame(string gameSceneName)
    {
        _sceneLoader.LoadScene(gameSceneName, showLoadingScreen: false);
    }

    public void ExitGame()
    {
        Debug.Log("Игра закрылась");
        Application.Quit();
    }
}
