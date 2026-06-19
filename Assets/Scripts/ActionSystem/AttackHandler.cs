using UnityEngine;

/// <summary>
/// Принимает события из анимаций и передаёт их текущему действию атаки.
/// </summary>
public class AttackHandler : MonoBehaviour
{
    private IAttackAction _currentAttackAction;

    public IAttackAction CurrentAttackAction => _currentAttackAction;

    public void SetCurrentAttackAction(IAttackAction action)
    {
        _currentAttackAction = action;
    }

    // Вызывается из Animation Event в момент удара
    public void OnAttackHit()
    {
        _currentAttackAction?.OnAttackHit(gameObject);
    }

    // Вызывается из Animation Event в конце анимации
    public void OnAttackEnd()
    {
        _currentAttackAction?.OnAttackEnd(gameObject);
        _currentAttackAction = null; // на всякий случай очищаем
    }
}