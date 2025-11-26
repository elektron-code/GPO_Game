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
        // Инициализация компонентов
        Instance = this;
        _inputSystemActions = new InputSystem_Actions();
        _inputSystemActions.Enable();
        _inputSystemActions.Player.Attack.started += Player_Attack_started;
    }

    private void Player_Attack_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        // Начало атаки игрока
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
}
