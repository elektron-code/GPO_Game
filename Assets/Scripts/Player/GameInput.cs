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
    private PlayerInput _inputSystemActions;

    /// <summary>
    /// Глобальный статический экземпляр класса <see cref="GameInput"/> (синглтон).
    /// </summary>
    public static GameInput Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        // Инициализация компонентов
        Instance = this;
        _inputSystemActions = GetComponent<PlayerInput>();
    }

    /// <summary>
    /// Возвращает нормализованный вектор перемещения, полученный из действия "Move" в карте "Player".
    /// </summary>
    /// <returns>Вектор двумерного ввода (x, y) в диапазоне [-1, 1].</returns>
    public Vector2 GetMovementVector()
    {
        Vector2 inputVector = _inputSystemActions.actions.FindAction("Move").ReadValue<Vector2>();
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
        return _inputSystemActions.actions.FindActionMap(actionMapName).FindAction(actionName);
    }

    /// <summary>
    /// Переключает активную ActionMap, за исключением Global_Input. Global_Input всегда активен.
    /// </summary>
    public void SwitchActionMap(string name)
    {
        foreach (var map in _inputSystemActions.actions.actionMaps)
        {
            if (map.name == name || map.name == "Global_Input")
            {
                map.Enable();
            }
            else
            {
                map.Disable();
            }
        }
    }
}