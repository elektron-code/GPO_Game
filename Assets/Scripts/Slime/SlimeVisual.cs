using UnityEngine;

public class SlimeVisual : MonoBehaviour
{
    [SerializeField] private EnemyAI _enemyAI;

    private Animator _animator;

    private const string _isRunning = "IsRunning";
    private const string _chasingSpeedMultiplier = "ChasingSpeedMultiplier";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        _animator.SetBool(_isRunning, _enemyAI.IsRunning);
        _animator.SetFloat(_chasingSpeedMultiplier, _enemyAI.GetRoamingAnimationSpeed());
    }
}
