using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    public Slider loadingSlider;
    public TMP_Text loadingText;
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        StartCoroutine(LoadNextScene());
    }

    IEnumerator LoadNextScene()
    {
        // Загружаем следующую сцену асинхронно
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
        asyncLoad.allowSceneActivation = false;

        // Этап 1: Загрузка ресурсов (0% → 90%)
        while (asyncLoad.progress < 0.9f)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            UpdateUI(progress, Mathf.RoundToInt(progress * 100) + "%");
            yield return null;
        }
        // Этап 2: Готовы активировать
        UpdateUI(1f, "Инициализация...");
        yield return new WaitForSeconds(0.2f);
        asyncLoad.allowSceneActivation = true;

        // Этап 3: Ждём полной активации сцены
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Этап 4: Запускаем генерацию мира
        yield return new WaitForEndOfFrame();

        BiomeGeneratorTilemap generator = FindFirstObjectByType<BiomeGeneratorTilemap>();
        if (generator != null)
        {
            yield return StartCoroutine(generator.GenerateMapWithProgress(
                onProgress: (p) =>
                {
                    UpdateUI(p, "Генерация: " + Mathf.RoundToInt(p * 100) + "%");
                },
                onComplete: () =>
                {
                    UpdateUI(1f, "Готово!");
                    // скрыть UI через 1 сек
                    StartCoroutine(HideUI());
                }
            ));
        }
        else
        {
            UpdateUI(1f, "Ошибка!");
        }

        GameStateController.Instance.SwitchState(GameState.Exploring);
    }

    void UpdateUI(float value, string text)
    {
        if (loadingSlider != null) loadingSlider.value = value;
        if (loadingText != null) loadingText.text = text;
    }

    // скрыть UI
    IEnumerator HideUI()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}