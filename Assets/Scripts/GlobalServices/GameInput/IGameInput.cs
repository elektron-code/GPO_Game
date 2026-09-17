using UnityEngine;
using UnityEngine.InputSystem;

public interface IGameInput 
{
    Vector2 GetMovementVector();
    InputAction GetAction(string actionMapName, string actionName);
    void SwitchActionMap(string name);
}
