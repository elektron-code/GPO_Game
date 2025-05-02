using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class SlimeVisual : MonoBehaviour
{
    [SerializeField] private EnemyAI _enemyAI;
    [SerializeField] private EnemyEntity _enemyEntity;

    private Animator _animator;

    private const string _isRunning = "IsRunning";
    private const string _chasingSpeedMultiplier = "ChasingSpeedMultiplier";
    private const string _attack = "Attack";
    private const string _takeHit = "TakeHit";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        _enemyAI.OnEnemyAttack += _enemyAI_OnEnemyAttack;
        _enemyEntity.OnTakeHit += _enemyEntity_OnTakeHit;
    }

    private void _enemyEntity_OnTakeHit(object sender, EventArgs e)
    {
        _animator.SetTrigger(_takeHit);
        Debug.Log("TakeHit");
    }

    private void OnDestroy()
    {
        _enemyAI.OnEnemyAttack -= _enemyAI_OnEnemyAttack;    
    }

    private void Update()
    {
        _animator.SetBool(_isRunning, _enemyAI.IsRunning);
        _animator.SetFloat(_chasingSpeedMultiplier, _enemyAI.GetRoamingAnimationSpeed());
    }

    private void _enemyAI_OnEnemyAttack(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(_attack);
    }

    public void TriggerAttackAnimationTurnOff()
    {
        _enemyEntity.PolygonColliderTurnOff();
    }

    public void TriggerAttackAnimationTurnOn()
    {
        _enemyEntity.PolygonColliderTurnOn();
    }
}
