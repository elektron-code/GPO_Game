using UnityEngine;
using VContainer;

public class MenuEventsSystem : MonoBehaviour
{
    [Inject] private ISceneLoader _sceneLoader;
    [Inject] private IMusicPlayer _musicPlayer;
    [Inject] private ISFXPlayer _sfxPlayer;

    private void Awake()
    {
        _musicPlayer.PlayMusic("MenuMusic");
    }

    public void StartGame(string gameSceneName)
    {
        _musicPlayer.StopMusic(0.5f);
        _sceneLoader.LoadScene(gameSceneName, showLoadingScreen: false);
    }

    public void ExitGame()
    {
        _musicPlayer.StopMusic(0.5f);
        Debug.Log("Игра закрылась");
        Application.Quit();
    }

    public void OnButtonHover()
    {
        _sfxPlayer.PlaySFX("MenuButtonHover", 0.7f);
    }
}
