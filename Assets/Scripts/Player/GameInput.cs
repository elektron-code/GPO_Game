using System;
using UnityEngine;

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

    private void Awake()
    {
        // Инициализация компонентов
        Instance = this;
        _inputSystemActions = new InputSystem_Actions();
        _inputSystemActions.Enable();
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
}
