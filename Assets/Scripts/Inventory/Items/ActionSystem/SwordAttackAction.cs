using Unity.VisualScripting;
using UnityEngine;

public class SwordAttackAction : IItemAction
{
    /// <summary>
    /// Оружие, которое атакует.
    /// </summary>
    private readonly Weapon _weapon;

    /// <summary>
    /// Время последней атаки.
    /// </summary>
    private float _lastAttackTime;

    /// <summary>
    /// Время между атаками.
    /// </summary>
    public float Cooldown => _weapon.AttackSpeed;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    public bool CanPerform(GameObject user)
    {
        // Проверяем: не на перезарядке
        return Time.time - _lastAttackTime >= Cooldown;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="user"></param>
    public void Perform(GameObject user)
    {
        _lastAttackTime = Time.time;

        //реализация ниже
    }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="SwordAttackAction"/>.
    /// </summary>
    /// <param name="weapon"></param>
    public SwordAttackAction(Weapon weapon)
    {
        _weapon = weapon;
    }
}
