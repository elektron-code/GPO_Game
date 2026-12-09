using System;
using UnityEngine;

/// <summary>
/// Описывает логику смены анимаций врага.
/// </summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyVisual : MonoBehaviour
{
    /// <summary>
    /// Объект ИИ врага.
    /// </summary>
    [SerializeField] private EnemyAI _enemyAI;

    /// <summary>
    /// Объект сущности врага.
    /// </summary>
    [SerializeField] private EnemyEntity _enemyEntity;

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
        _enemyAI.OnEnemyAttack += OnEnemyAttack;
        _enemyEntity.OnTakeHit += OnTakeHit;
    }

    /// <summary>
    /// Активирует анимацию смерти врага.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void OnDeath(object sender, EventArgs e)
    {
        _animator.SetBool(_isDie, true);
        _spriteRenderer.sortingOrder = -1;
    }

    /// <summary>
    /// Активирует анмиацию получения урона врагом.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void OnTakeHit(object sender, EventArgs e)
    {
        _animator.SetTrigger(_takeHit);
        //Debug.Log("Враг получил урон");
    }

    /// <summary>
    /// Отписывается от события нанесения урона врагом.
    /// </summary>
    private void OnDestroy()
    {
        _enemyAI.OnEnemyAttack -= OnEnemyAttack;    
    }

    private void Update()
    {
        _animator.SetBool(_isRunning, _enemyAI.IsRunning);
        _animator.SetFloat(_chasingSpeedMultiplier, _enemyAI.GetRoamingAnimationSpeed());
    }

    /// <summary>
    /// Активирует анимацию атаки врага.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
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
}
