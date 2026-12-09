using System;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Описывает логику смены анимаций врага.
/// </summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class HogVisual : MonoBehaviour
{
    /// <summary>
    /// Объект ИИ врага.
    /// </summary>
    [SerializeField] private HogAI _hogAI;

    /// <summary>
    /// Объект сущности врага.
    /// </summary>
    [SerializeField] private HogEntity _enemyEntity;

    /// <summary>
    /// Аниматор.
    /// </summary>
    private Animator _animator;

    /// <summary>
    /// Флаг для анимации "IsRunning".
    /// </summary>
    private const string _isRunning = "IsRunning";

    /// <summary>
    /// Флаг для анимации "ChasingSpeedMultiplier".
    /// </summary>
    private const string _chasingSpeedMultiplier = "ChasingSpeedMultiplier";

    /// <summary>
    /// Флаг для анимации "Attack".
    /// </summary>
    private const string _attack = "Attack";

    /// <summary>
    /// Флаг для анимации "TakeHit".
    /// </summary>
    private const string _takeHit = "TakeHit";

    /// <summary>
    /// Флаг для анимации "IsDie".
    /// </summary>
    private const string _isDie = "IsDie";

    /// <summary>
    /// Флаг для анмимации "PreparingChange".
    /// </summary>
    private const string _preparingCharge = "PreparingCharge";

    /// <summary>
    /// Флаг для анимации "Charging".
    /// </summary>
    private const string _charging = "Charging";

    /// <summary>
    /// Флаг для отмены подготовки заряда.
    /// </summary>
    private bool _shouldCancelPreparation;

    /// <summary>
    /// Объект SptiteRenderer.
    /// </summary>
    SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        _hogAI.OnEnemyAttack += OnEnemyAttack;
        _enemyEntity.OnTakeHit += OnTakeHit;

        _hogAI.OnChargePreparationStart += OnChargePreparationStart;
        _hogAI.OnChargeStart += OnChargeStart;
    }

    /// <summary>
    /// Активирует анимацию смерти врага.
    /// </summary>
    private void OnDeath(object sender, EventArgs e)
    {
        _animator.SetBool(_isDie, true);
        _spriteRenderer.sortingOrder = -1;
    }

    /// <summary>
    /// Активирует анмиацию получения урона врагом.
    /// </summary>
    private void OnTakeHit(object sender, EventArgs e)
    {
        _animator.SetTrigger(_takeHit);
        //Debug.Log("Враг получил урон");
    }

    /// <summary>
    /// Обрабатывает подготовку к заряду
    /// </summary>
    private void OnChargePreparationStart(object sender, EventArgs e)
    {
        _animator.SetTrigger(_preparingCharge);
        //Debug.Log("Анимация: подготовка к заряду");
    }

    /// <summary>
    /// Обрабатывает начало заряда
    /// </summary>
    private void OnChargeStart(object sender, EventArgs e)
    {
        _animator.SetTrigger(_charging);
        //Debug.Log("Анимация: заряд начался");
    }

    /// <summary>
    /// Отписывается от событий при уничтожении объекта.
    /// </summary>
    private void OnDestroy()
    {
        _hogAI.OnEnemyAttack -= OnEnemyAttack;
        _hogAI.OnChargePreparationStart -= OnChargePreparationStart;
        _hogAI.OnChargeStart -= OnChargeStart;
    }

    private void Update()
    {
        //Cбрасываем триггеры после использования
        ResetTriggersAfterUse();

        _animator.SetBool(_isRunning, _hogAI.IsRunning);
        _animator.SetFloat(_chasingSpeedMultiplier, _hogAI.GetRoamingAnimationSpeed());

        // Отмена подготовки когда враг не в состоянии подготовки
        _shouldCancelPreparation = _hogAI.CurrentState != HogAI.State.PreparingCharge &&
                                  _animator.GetCurrentAnimatorStateInfo(0).IsName("HogPreparingCharge");
        _animator.SetBool("CancelPreparation", _shouldCancelPreparation);

    }

    /// <summary>
    /// Активирует анимацию атаки врага.
    /// </summary>
    private void OnEnemyAttack(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(_attack);
    }

    /// <summary>
    /// Вызываает отключение PolygonCollider.
    /// </summary>
    public void TriggerAttackAnimationTurnOff()
    {
        _enemyEntity.PolygonColliderTurnOff();
    }

    /// <summary>
    /// Вызываеи включение PolygonCollider.
    /// </summary>
    public void TriggerAttackAnimationTurnOn()
    {
        _enemyEntity.PolygonColliderTurnOn();
    }

    /// <summary>
    /// Сбрасывает триггеры после того как они были использованы
    /// </summary>
    private void ResetTriggersAfterUse()
    {
        // Сбрасываем PreparingCharge триггер если не в состоянии подготовки
        if (_hogAI.CurrentState != HogAI.State.PreparingCharge)
        {
            _animator.ResetTrigger(_preparingCharge);
        }

        // Сбрасываем Charging триггер если не в состоянии заряда
        if (_hogAI.CurrentState != HogAI.State.Charging)
        {
            _animator.ResetTrigger(_charging);
        }
    }
}
