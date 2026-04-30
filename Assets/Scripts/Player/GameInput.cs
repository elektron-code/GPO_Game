using Unity.VisualScripting;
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
    /// Инициализирует синглтон и создаёт экземпляр системы ввода.
    /// Уничтожает дубликаты объекта.
    /// </summary>
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _inputSystemActions = new InputSystem_Actions();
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

    /// <summary>
    /// Возвращает нормализованный вектор перемещения, полученный из действия "Move" в карте "Player".
    /// </summary>
    /// <returns>Вектор двумерного ввода (x, y) в диапазоне [-1, 1].</returns>
    public Vector2 GetMovementVector()
    {
        return _inputSystemActions.Player.Move.ReadValue<Vector2>();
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
}