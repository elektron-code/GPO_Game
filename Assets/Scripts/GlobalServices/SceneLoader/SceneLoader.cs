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
            ShowLoadingScreen();

        // Асинхронная загрузка сцены
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        // Имитация прогресса (реальный прогресс идёт до 0.9, потом стоит)
        while (asyncLoad.progress < 0.9f)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            UpdateLoadingProgress(progress);
            await System.Threading.Tasks.Task.Yield(); // Аналог yield return null
        }

        // Прогресс 100% - активируем сцену
        UpdateLoadingProgress(1f);
        asyncLoad.allowSceneActivation = true;

        // Ждём полной активации
        while (!asyncLoad.isDone)
        {
            await System.Threading.Tasks.Task.Yield();
        }

        HideLoadingScreen();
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

    private void ShowLoadingScreen()
    {
        if (_loadingScreenInstance != null)
            return;

        // Загружаем префаб экрана загрузки из Resources 
        GameObject loadingPrefab = Resources.Load<GameObject>("LoadingScreen");
        if (loadingPrefab == null)
        {
            Debug.LogWarning("LoadingScreen prefab not found in Resources. Creating default.");
            loadingPrefab = CreateDefaultLoadingScreen();
        }

        _loadingScreenInstance = _container.Instantiate(loadingPrefab);
        _loadingScreen = _loadingScreenInstance.GetComponent<ILoadingScreen>();

        if (_loadingScreen == null)
            Debug.LogError("LoadingScreen prefab must have a component implementing ILoadingScreen!");
    }

    private void UpdateLoadingProgress(float progress)
    {
        _loadingScreen?.SetProgress(progress);
    }

    private void HideLoadingScreen()
    {
        if (_loadingScreenInstance != null)
        {
            UnityEngine.Object.Destroy(_loadingScreenInstance);
            _loadingScreenInstance = null;
            _loadingScreen = null;
        }
    }

    private GameObject CreateDefaultLoadingScreen()
    {
        // Создаём простой Canvas с полосой прогресса
        GameObject go = new GameObject("LoadingScreen");
        // ... код создания простого UI (можно пропустить, лучше сразу сделать префаб)
        return go;
    }
}