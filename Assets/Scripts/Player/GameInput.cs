using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Отслеживает и предоставляет доступ к вводу игрока через систему Input System.
/// Реализует паттерн синглтон для глобального доступа.
/// </summary>
public class GameInput : MonoBehaviour
{
    /// <summary>
    /// Экземпляр сгенерированного класса действий ввода.
    /// </summary>
    private InputSystem_Actions _inputSystemActions;

    /// <summary>
    /// Глобальный статический экземпляр класса <see cref="GameInput"/> (синглтон).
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
    }

    /// <summary>
    /// Включает все карты действий ввода при активации объекта.
    /// </summary>
    private void OnEnable()
    {
        _inputSystemActions.Enable();
        _inputSystemActions.Player.Attack.started += Player_Attack_started;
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
    /// Отключает все карты действий ввода при деактивации объекта.
    /// </summary>
    private void OnDisable()
    {
        _inputSystemActions.Disable();
    }


    /// <summary>
    /// Возвращает нормализованный вектор перемещения, полученный из действия "Move" в карте "Player".
    /// </summary>
    /// <returns>Вектор двумерного ввода (x, y) в диапазоне [-1, 1].</returns>
    public Vector2 GetMovementVector()
    {
        Vector2 inputVector = _inputSystemActions.Player.Move.ReadValue<Vector2>();
        return inputVector;
    }

    /// <summary>
    /// Возвращает действие ввода по имени карты и имени действия.
    /// </summary>
    /// <param name="actionMapName">Имя карты действий (например, "Player").</param>
    /// <param name="actionName">Имя действия (например, "Move").</param>
    /// <returns>Экземпляр <see cref="InputAction"/>, если найден; иначе <c>null</c>.</returns>
    public InputAction GetAction(string actionMapName, string actionName)
    {
        if (_inputSystemActions != null)
        {
            return _inputSystemActions.asset.FindActionMap(actionMapName)?.FindAction(actionName);
        }
        return null;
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