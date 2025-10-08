using UnityEngine;
using System;

/// <summary>
/// Хранит логику меча.
/// </summary>
public class Sword : MonoBehaviour
{
    /// <summary>
    /// Колайдер меча.
    /// </summary>
    private PolygonCollider2D _polygonColider2D;

    /// <summary>
    /// Время между атаками.
    /// </summary>
    [SerializeField] private float _attackCooldown = 0.4f;

    /// <summary>
    /// Флаг на атаку.
    /// </summary>
    private bool _canAttack = true;

    /// <summary>
    /// Урон для меча.
    /// </summary>
    [SerializeField] public int _damageAmount = 2;

    /// <summary>
    /// Событие при махании меча.
    /// </summary>
    public event EventHandler OnSwordSwing;

    /// <summary>
    /// Звук взмахивания меча.
    /// </summary>
    private AudioSource _swingSwordSound;

    private void Awake()
    {
        _polygonColider2D = GetComponent<PolygonCollider2D>();
        _swingSwordSound = GetComponent<AudioSource>();
    }
    private void Start()
    {
        AttackColiderTurnOff();
    }

    /// <summary>
    /// Отключает объекта меча и коллайдера.
    /// </summary>
    public void AttackColiderTurnOff()
    {
        _polygonColider2D.enabled = false;
    }

    /// <summary>
    /// Включает объекта меча и коллайдера.
    /// </summary>
    public void AttackColiderTurnOn()
    {
        _polygonColider2D.enabled = true;
    }

    /// <summary>
    /// Выполняет атаку.
    /// </summary>
    public void Attack()
    {
        if (!_canAttack) return;

        _canAttack = false;
        this.gameObject.SetActive(true);
        AttackColiderTurnOn();
        OnSwordSwing?.Invoke(this, EventArgs.Empty);
        _swingSwordSound.Play();

        //Запускаем таймер отката
        Invoke(nameof(ResetAttack), _attackCooldown);
    }

    /// <summary>
    /// Сбрасывает атаку.
    /// </summary>
    private void ResetAttack()
    {
        AttackColiderTurnOff();
        _canAttack = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if (collision.transform.TryGetComponent(out EnemyEntity enemyEntity))
        //{
        //    enemyEntity.TakeDamage(_damageAmount);
        //}
    }
}
