using System;
using UnityEngine;

/// <summary>
/// Хранит проигрывание анимации у меча.
/// </summary>
public class SwordVisual : MonoBehaviour
{
    /// <summary>
    /// Триггер для атаки.
    /// </summary>
    private const string _attackTrigger = "Attack";

    /// <summary>
    /// Аниматор, использующий для анимации меча.
    /// </summary>
    private Animator _animator;

    /// <summary>
    /// Объект меча.
    /// </summary>
    [SerializeField] private Sword _sword;

    private void Awake()
    {
        // Инициализация аниматора
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        // Получение триггера и выполнение логики меча
        _sword.OnSwordSwing += Sword_OnSwordSwing;
    }

    private void Sword_OnSwordSwing(object sender, EventArgs e)
    {
        // Получение триггера
        _animator.SetTrigger(_attackTrigger);
    }

    /// <summary>
    /// Срабатывание триггера для отключения коллайдер и меч.
    /// </summary>
    public void TriggerEndAttackAnimation()
    {
        _sword.AttackColiderTurnOff();
    }

    /// <summary>
    /// Срабатывание триггера для включения коллайдер и меч.
    /// </summary>
    public void TriggerStartAttackAnimation()
    {
        _sword.AttackColiderTurnOn();
    }
}
