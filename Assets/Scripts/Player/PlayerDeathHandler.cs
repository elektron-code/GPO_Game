using System.Collections;
using UnityEngine;
using VContainer;

/// <summary>
/// Управляет жизненным циклом смерти и воскрешения игрока.
/// </summary>
public class PlayerDeathHandler : MonoBehaviour
{
    [Inject] private IRespawnService _respawnService;
    [Inject] private IGameStateController _gameStateController;
    [Inject] private DeathScreenView _deathScreenView;
    [Inject] private ISceneLoader _sceneLoader;

    [Inject] private ISaveLoadService _saveLoadService;

    private Animator _playerAnimator;
    private IHealthData _healthData;
    private Transform _playerTransform;
    private readonly int _isDead = Animator.StringToHash("IsDead");

    private void Awake()
    {
        // Подписываемся на динамический спавн игрока.
        PlayerEvents.OnPlayerSpawned += HandlePlayerSpawned;
    }

    private void Start()
    {
        if (_deathScreenView != null)
        {
            _deathScreenView.OnRespawnRequested += HandleRespawnRequested; 
            _deathScreenView.OnExitToMenuRequested += HandleExitToMenuRequested;
        }
    }

    /// <summary>
    /// Обрабатывает логику спавна игрока.
    /// </summary>
    /// <param name="playerTransform"></param>
    private void HandlePlayerSpawned(Transform playerTransform)
    {
        // Отписываемся от предыдущего игрока, если был
        UnsubscribeFromCurrentPlayer();

        _playerTransform = playerTransform;

        if (_playerTransform != null)
        {
            _playerAnimator = _playerTransform.GetComponentInChildren<Animator>();

            // Получаем IHealthData с объекта игрока
            if (_playerTransform.TryGetComponent<IHealthData>(out var healthData))
            {
                _healthData = healthData;
                _healthData.OnDeath += HandlePlayerDeath;
            }
            else
            {
                Debug.LogError("[PlayerDeathHandler] На объекте игрока не найден компонент IHealthData!");
            }
        }
    }

    /// <summary>
    /// Обрабатывает событие гибели игрока.
    /// </summary>
    private void HandlePlayerDeath()
    {
        // Блокируем управление, переводя в состояние GameState.Death
        _gameStateController.SwitchState(GameState.Death);

        
        // Проигрываем анимацию смерти
        if (_playerAnimator != null)
        {
            _playerAnimator.SetBool(_isDead, true);
        }


        // Дожидаемся завершения анимации и покажем экран смерти
        StartCoroutine(DeathSequenceRoutine());

    }
    private IEnumerator DeathSequenceRoutine()
    {
        // Задержка для проигрывания анимации смерти перед вызовом UI
        yield return new WaitForSecondsRealtime(1.2f);

        // Показываем экран смерти
        _deathScreenView.Show();
    }

    /// <summary>
    /// Логика воскрешения игрока.
    /// </summary>
    private void HandleRespawnRequested()
    {
        // Сброс здоровья до максимума
        _healthData?.ResetHealth();

        // Сброс эффектов (Заготовка под EffectContainer.ClearAllEffects())
        //EffectContainer.ClearAllEffects();
  
        // Сброс флагов аниматора
        if (_playerAnimator != null)
        {
            _playerAnimator.SetBool(_isDead, false);
        }

        // Перемещение в точку респавна
        if (_playerTransform != null && _respawnService != null)
        {
            _playerTransform.position = _respawnService.GetRespawnPosition();
        }

        // Скрытие экрана смерти
        _deathScreenView.Hide();

        // Переключение в исследование мира
        _gameStateController.SwitchState(GameState.Exploring);
    }

    /// <summary>
    /// Логика выхода в главное меню.
    /// </summary>
    private void HandleExitToMenuRequested()
    {
        _deathScreenView.HideInstant();
        _gameStateController.SwitchState(GameState.MainMenu);
        _sceneLoader.LoadScene("MainMenu");
    }

    private void UnsubscribeFromCurrentPlayer()
    {
        if (_healthData != null)
        {
            _healthData.OnDeath -= HandlePlayerDeath;
            _healthData = null;
        }
    }

    private void OnDestroy()
    {
        // Отписываемся от всех событий при уничтожении
        PlayerEvents.OnPlayerSpawned -= HandlePlayerSpawned;
        UnsubscribeFromCurrentPlayer();

        if (_deathScreenView != null)
        {
            _deathScreenView.OnRespawnRequested -= HandleRespawnRequested;
            _deathScreenView.OnExitToMenuRequested -= HandleExitToMenuRequested;
        }
    }
}
