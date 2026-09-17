using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

/// <summary>
/// Загружает сцены с возможностью показа экрана загрузки.
/// </summary>
public class SceneLoader : ISceneLoader
{
    private readonly IObjectResolver _container;
    private GameObject _loadingScreenInstance;
    private ILoadingScreen _loadingScreen;

    // Конструктор с DI - контейнер нужен, чтобы создавать префабы через DI
    public SceneLoader(IObjectResolver container)
    {
        _container = container;
    }

    public async void LoadScene(string sceneName, bool showLoadingScreen = true)
    {
        if (showLoadingScreen)
        {
            ShowLoadingScreen();
            _loadingScreen?.SetText("Загрузка...");
            _loadingScreen?.SetProgress(0f);
        }

        // Асинхронная загрузка сцены
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        // Отслеживаем прогресс загрузки (0 - 0.9)
        while (asyncLoad.progress < 0.9f)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);

            if (showLoadingScreen)
            {
                _loadingScreen?.SetProgress(progress);
                _loadingScreen?.SetText($"Загрузка: {Mathf.RoundToInt(progress * 100)}%");
            }

            await System.Threading.Tasks.Task.Yield();
        }

        // Прогресс 100% - активируем сцену
        if (showLoadingScreen)
        {
            _loadingScreen?.SetProgress(1f);
            _loadingScreen?.SetText("Инициализация...");
        }

        asyncLoad.allowSceneActivation = true;

        // Ждём полной активации
        while (!asyncLoad.isDone)
        {
            await System.Threading.Tasks.Task.Yield();
        }
        // Здесь загрузочный экран не скрываем. Скрываем в инициализоторе сцены
    }

    public void LoadScene(int sceneIndex, bool showLoadingScreen = true)
    {
        string sceneName = SceneManager.GetSceneByBuildIndex(sceneIndex).name;
        LoadScene(sceneName, showLoadingScreen);
    }

    public void ReloadCurrentScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        LoadScene(currentScene);
    }

    public void UpdateLoadingProgress(float progress)
    {
        _loadingScreen?.SetProgress(Mathf.Clamp01(progress));
    }

    public void UpdateLoadingText(string message)
    {
        _loadingScreen?.SetText(message);
    }

    private void ShowLoadingScreen()
    {
        if (_loadingScreenInstance != null)
            return;

        // Загружаем префаб экрана загрузки из Resources
        GameObject loadingPrefab = Resources.Load<GameObject>("Prefabs/LoadingScreen");
        if (loadingPrefab == null)
        {
            Debug.LogError("LoadingScreen prefab not found in Resources!");
            return;
        }

        _loadingScreenInstance = _container.Instantiate(loadingPrefab);
        _loadingScreen = _loadingScreenInstance.GetComponent<ILoadingScreen>();

        if (_loadingScreen == null)
        {
            Debug.LogError("LoadingScreen prefab must have a component implementing ILoadingScreen!");
            return;
        }

        // Показываем экран
        _loadingScreen.Show();
    }

    public void HideLoadingScreen()
    {
        if (_loadingScreenInstance != null)
        {
            var screen = _loadingScreenInstance.GetComponent<ILoadingScreen>();
            screen?.Hide();

            // Уничтожаем после скрытия (даём время на анимацию)
            UnityEngine.Object.Destroy(_loadingScreenInstance, 0.3f);
            _loadingScreenInstance = null;
            _loadingScreen = null;
        }
    }
}