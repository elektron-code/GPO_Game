using UnityEngine;

/// <summary>
/// Интерфейс для действий атаки (требуют синхронизации с анимацией).
/// </summary>
public interface IAttackAction : IItemAction
{
    void OnAttackHit(GameObject user);   // вызывается из анимации в момент удара
    void OnAttackEnd(GameObject user);   // вызывается по окончании анимации
}