using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Отслеживает ввод данных игрока.
/// </summary>
public class GameInput : MonoBehaviour
{
    /// <summary>
    /// Компонент для отслеживания ввода.
    /// </summary>
    private InputSystem_Actions _inputSystemActions;

    /// <summary>
    /// Возвращает и задает объект GameInput.
    /// </summary>
    public static GameInput Instance { get; private set; }

    /// <summary>
    /// Событие при атаке игрока.
    /// </summary>
    public event EventHandler OnPlayerAttack;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        // Инициализация компонентов
        Instance = this;
        _inputSystemActions = new InputSystem_Actions();
        _inputSystemActions.Enable();
        _inputSystemActions.Player.Attack.started += Player_Attack_started;
    }

    /// <summary>
    /// Включает все карты действий ввода при активации объекта.
    /// </summary>
    private void OnEnable()
    {
        _inputSystemActions.Enable();
    }

    /// <summary>
    /// Отключает все карты действий ввода при деактивации объекта.
    /// </summary>
    private void OnDisable()
    {
        _inputSystemActions.Disable();
    }

    /// <summary>
    /// Освобождает ресурсы системы ввода при уничтожении объекта,
    /// предотвращая утечки памяти.
    /// </summary>
    private void OnDestroy()
    {
        _inputSystemActions?.Dispose();
        _inputSystemActions = null;
    }

    private bool _isGameplayInputEnabled = true;

    private void Player_Attack_started(InputAction.CallbackContext obj)
    {
        // Двойная проверка: и на паузу, и на флаг ввода
        if (Time.timeScale == 0 || !_isGameplayInputEnabled) return;

        OnPlayerAttack?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Создает и возвращает вектор для передвижения.
    /// </summary>
    /// <returns>Входной вектор.</returns>
    public Vector2 GetMovementVector()
    {
        Vector2 inputVector = _inputSystemActions.Player.Move.ReadValue<Vector2>();
        return inputVector;
    }

    /// <summary>
    /// Получает действие (InputAction) по имени Action Map и имени действия.
    /// </summary>
    /// <param name="actionMapName">Имя Action Map.</param>
    /// <param name="actionName">Имя действия.</param>
    /// <returns>Действие (InputAction) или null, если не найдено.</returns>
    public InputAction GetAction(string actionMapName, string actionName)
    {
        return _inputSystemActions.asset.FindActionMap(actionMapName).FindAction(actionName);
    }

    /// <summary>
    /// Включает или отключает ввод для игрока (движение и атака)
    /// </summary>
    public void SetPlayerGameplayInputEnabled(bool enabled)
    {
        _isGameplayInputEnabled = enabled;

        if (enabled)
        {
            _inputSystemActions.Player.Enable();
        }
        else
        {
            _inputSystemActions.Player.Disable();

            // Сбрасываем состояние всех действий
            _inputSystemActions.Player.Attack.Reset();
            _inputSystemActions.Player.Move.Reset();
        }
    }
}