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

    public async void StartGame(string gameSceneName)
    {
        _musicPlayer.StopMusic(0.5f);
        _sceneLoader.LoadScene(gameSceneName, showLoadingScreen: true);
        await System.Threading.Tasks.Task.Delay(100);
    }

    public void ExitGame()
    {
        _musicPlayer.StopMusic(0.5f);
        Application.Quit();
    }

    public void OnButtonHover()
    {
        _sfxPlayer.PlaySFX("MenuButtonHover", 0.7f);
    }
}
