using UnityEngine;

/// <summary>
/// Интерфейс для реализации логики использования предметов.
/// </summary>
public interface IItemAction
{
    bool CanPerform(GameObject user);
    void Perform(GameObject User);
    float Cooldown { get; }
}