using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Отслеживает и предоставляет доступ к вводу игрока через систему Input System.
/// </summary>
public class GameInput : IGameInput
{
    /// <summary>
    /// Экземпляр сгенерированного класса действий ввода.
    /// </summary>
    private InputSystem_Actions _inputSystemActions;

    // Instance временно - для обратной совместимости. После перехода всех систем на DI - удалить.
    public static GameInput Instance;

    public GameInput()
    {
        _inputSystemActions = new InputSystem_Actions();
        _inputSystemActions.Enable();
        Instance = this;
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
        var actionMap = _inputSystemActions.asset.FindActionMap(actionMapName);
        return actionMap?.FindAction(actionName);
    }

    /// <summary>
    /// Переключает активную ActionMap, за исключением Global_Input. Global_Input всегда активен.
    /// </summary>
    public void SwitchActionMap(string name)
    {
        // Позже переписать под более лаконичное решение.

        // Отключаем все карты
        _inputSystemActions.Player.Disable();
        _inputSystemActions.Global_Input.Disable();
        _inputSystemActions.Inventory.Disable();
        _inputSystemActions.Map.Disable();
        _inputSystemActions.MainMenu.Disable();
        _inputSystemActions.InGameMenu.Disable();
        _inputSystemActions.Interaction.Disable();
        _inputSystemActions.QuestBoard.Disable();

        // Включаем нужную
        switch (name)
        {
            case "Player":
                _inputSystemActions.Player.Enable();
                break;
            case "Global_Input":
                _inputSystemActions.Global_Input.Enable();
                break;
            case "Inventory":
                _inputSystemActions.Inventory.Enable();
                break;
            case "Map":
                _inputSystemActions.Map.Enable();
                break;
            case "MainMenu":
                _inputSystemActions.MainMenu.Enable();
                break;
            case "InGameMenu":
                _inputSystemActions.InGameMenu.Enable();
                break;
            case "Interaction":
                _inputSystemActions.Interaction.Enable();
                break;
            case "QuestBoard":
                _inputSystemActions.QuestBoard.Enable();
                break;
        }

        // Global_Input всегда активен
        _inputSystemActions.Global_Input.Enable();
    }
}