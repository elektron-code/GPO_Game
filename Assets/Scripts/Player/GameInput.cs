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

    void OnDestroy()
    {
        if (_inputSystemActions != null)
        {
            _inputSystemActions.Disable(); // ← Explicitly disable first!
            _inputSystemActions.Dispose();
            _inputSystemActions = null;
        }
        Instance = null;
    }
}
