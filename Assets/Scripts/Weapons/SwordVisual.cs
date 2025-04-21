using System;
using Unity.VisualScripting;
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

    /// <summary>
    /// Шаг атаки.
    /// </summary>
    private int _attackStep = 0;

    /// <summary>
    /// Время с последней атаки.
    /// </summary>
    private float _timeSinceLastAttack;

    /// <summary>
    /// Максимальное время для комбо.
    /// </summary>
    private float _comboMaxDelay = 1f;

    /// <summary>
    /// Флаг, идет ли атака.
    /// </summary>
    private bool _isAttacking;

    private void Awake()
    {
        // Инициализация аниматора
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        // Получение триггера и выполнение логики меча
        _sword.OnSwordSwing += Sword_OnSwordSwing;
        _sword.gameObject.SetActive(false);
    }

    private void Update()
    {
        _timeSinceLastAttack += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (!_isAttacking)
            {
                // Начинаем первую атаку
                _attackStep = 1;
                _animator.SetInteger("AttackStep", _attackStep);
                _animator.SetTrigger(_attackTrigger);
                _timeSinceLastAttack = 0f;
                _isAttacking = true;
                _sword.gameObject.SetActive(true);
            }

            else if (_attackStep == 1 && _timeSinceLastAttack <= _comboMaxDelay)
            {
                // Продолжаем комбо
                _attackStep = 2;
                _animator.SetInteger("AttackStep", _attackStep);
                _timeSinceLastAttack = 0f;
            }
        }

        // Если слишком долго нет нажатия — сбрасываем
        if (_isAttacking && _timeSinceLastAttack > _comboMaxDelay)
        {
            ResetAttack();
        }
    }

    /// <summary>
    /// Возвращает анимацию в начало.
    /// </summary>
    void ResetAttack()
    {
        _attackStep = 0;
        _animator.SetInteger("AttackStep", 0);
        _isAttacking = false;
        _sword.gameObject.SetActive(false);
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
        if (_isAttacking && _attackStep < 2 && _timeSinceLastAttack > _comboMaxDelay)
        {
            ResetAttack();
        }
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
