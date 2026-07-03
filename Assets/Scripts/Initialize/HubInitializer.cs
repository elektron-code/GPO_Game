using UnityEngine;
using VContainer;
using System.Collections;
using VContainer.Unity;

/// <summary>
/// Инициализирует хаб/игровую сцену после загрузки.
/// Управляет процессом загрузки и обновляет экран загрузки через SceneLoader.
/// </summary>
public class HubInitializer : MonoBehaviour
{
    [Inject] private ISceneLoader _sceneLoader;
    [Inject] private IGameStateController _gameStateController;
    [Inject] private IObjectResolver _container;

    [Header("Scene Settings")]
    [SerializeField] private bool _needsWorldGeneration = true;

    [Header("Player")]
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private Transform _spawnPoint;

    private void Start()
    {
        StartCoroutine(InitializeScene());
    }

    private IEnumerator InitializeScene()
    {
        _sceneLoader.UpdateLoadingText("Инициализация сцены...");
        _sceneLoader.UpdateLoadingProgress(0f);

        // ===== Генерация мира =====
        yield return StartCoroutine(GenerateWorld());

        // ===== Создание игрока =====
        yield return StartCoroutine(SpawnPlayer());

        // ===== Скрываем экран загрузки =====
        _sceneLoader.UpdateLoadingText("Готово!");
        _sceneLoader.UpdateLoadingProgress(1f);

        yield return new WaitForSeconds(0.5f);

        _sceneLoader.HideLoadingScreen();

        // ===== Переключение состояния =====
        _gameStateController.SwitchState(GameState.Exploring);
    }

    private IEnumerator GenerateWorld()
    {
        _sceneLoader.UpdateLoadingText("Генерация мира...");
        _sceneLoader.UpdateLoadingProgress(0.1f);

        // Находим генератор на сцене
        var generator = FindFirstObjectByType<BiomeGeneratorTilemap>();

        if (generator != null)
        {
            // Запускаем генерацию с прогрессом
            yield return StartCoroutine(generator.GenerateMapWithProgress(
                onProgress: (progress) =>
                {
                    // Прогресс от 0.1 до 0.7 (10% - 70%)
                    float p = 0.1f + progress * 0.6f;
                    _sceneLoader.UpdateLoadingProgress(p);
                    _sceneLoader.UpdateLoadingText($"Генерация мира...");
                },
                onComplete: () =>
                {
                    _sceneLoader.UpdateLoadingProgress(0.7f);
                    _sceneLoader.UpdateLoadingText("Мир создан!");
                }
            ));
        }
        else
        {
            Debug.LogWarning("[HubInitializer] BiomeGeneratorTilemap not found, skipping world generation");
            _sceneLoader.UpdateLoadingProgress(0.7f);
        }

        yield return null;
    }

    private IEnumerator SpawnPlayer()
    {
        _sceneLoader.UpdateLoadingText("Появление игрока...");
        _sceneLoader.UpdateLoadingProgress(0.75f);

        // Ищем существующего игрока
        var existingPlayer = FindFirstObjectByType<Player>();
        if (existingPlayer != null)
        {
            Debug.Log("[HubInitializer] Player already exists");
            yield break;
        }

        // Создаём игрока из префаба
        if (_playerPrefab != null)
        {
            Vector3 spawnPosition = _spawnPoint != null
                ? _spawnPoint.position
                : Vector3.zero;

            GameObject playerGO = _container.Instantiate(_playerPrefab, spawnPosition, Quaternion.identity);
            Debug.Log($"[HubInitializer] Player spawned at {spawnPosition}");
            PlayerEvents.OnPlayerSpawned?.Invoke(playerGO.transform);
        }

        _sceneLoader.UpdateLoadingProgress(0.85f);

        yield return null;
    }
}