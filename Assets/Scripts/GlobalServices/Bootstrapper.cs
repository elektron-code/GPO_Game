using UnityEngine;
using VContainer;

/// <summary>
/// Первая сцена игры. Инициализирует глобальные сервисы и загружает главное меню.
/// </summary>
public class Bootstrapper : MonoBehaviour
{
    [Inject] private ISceneLoader _sceneLoader;

    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Start()
    {
        // Для тестов скипаем загрузку меню. Сразу загружаем игровую сцену.
        //LoadMainMenu();

        LoadHub();
    }

    private void LoadMainMenu()
    {
        Debug.Log("Boot: Loading MainMenu...");

        // Загружаем главное меню (без экрана загрузки)
        _sceneLoader.LoadScene(mainMenuSceneName, showLoadingScreen: false);

        Destroy(gameObject);
    }

    private void LoadHub()
    {

        _sceneLoader.LoadScene("HubScene", showLoadingScreen: true);
    }
}