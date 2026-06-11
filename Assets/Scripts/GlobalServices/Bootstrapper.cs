using UnityEngine;
using VContainer;

/// <summary>
/// Первая сцена игры. Инициализирует глобальные сервисы и загружает главное меню.
/// </summary>
public class Bootstrapper : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Inject] private ISceneLoader _sceneLoader;

    private void Start()
    {
        LoadMainMenu();
    }

    private void LoadMainMenu()
    {
        Debug.Log("Boot: Loading MainMenu...");

        // Загружаем главное меню (без экрана загрузки)
        _sceneLoader.LoadScene(mainMenuSceneName, showLoadingScreen: false);

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        Debug.Log("Bootstrapper is dead!");
    }
}