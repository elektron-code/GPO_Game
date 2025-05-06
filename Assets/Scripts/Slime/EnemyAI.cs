using UnityEngine;
using UnityEngine.AI;
using Alchemist.Utils;
using System;

/// <summary>
/// Описывает логику поведения врага.
/// </summary>
public class EnemyAI : MonoBehaviour
{
    /// <summary>
    /// Начальное состояние варага.
    /// </summary>
    [SerializeField] private State _startingState;

    /// <summary>
    /// Максимальное расстояние брождения.
    /// </summary>
    [SerializeField] private float _roamingDistanceMax = 7f;

    /// <summary>
    /// Минимальное расстояние брождения.
    /// </summary>
    [SerializeField] private float _roamingDistanceMin = 3f;

    /// <summary>
    /// Максимальное время, в течение которого может передвигаться враг до новой точки.
    /// </summary>
    [SerializeField] private float _roamingTimerMax = 2f;

    /// <summary>
    /// Флаг, обозначающий, может ли враг преследовать игрока.
    /// </summary>
    [SerializeField] private bool _isChasingEnemy = false;

    /// <summary>
    /// Флаг, обозначающий, может лм враг атаковать игрока.
    /// </summary>
    [SerializeField] private bool _isAttackingEnemy = false;

    /// <summary>
    /// Расстояние, с которого враг может атаковать игрока.
    /// </summary>
    [SerializeField] private float _attackingDistance = 2f;

    /// <summary>
    /// Скорость атаки врага.
    /// </summary>
    [SerializeField] private float _attackRate = 2f;

    /// <summary>
    /// Расстояние, с которого враг "видит" игрока и начинает преследование.
    /// </summary>
    [SerializeField] private float _chasingDistance = 4f;

    /// <summary>
    /// Во сколько раз увеличивается скорость врага при преследовании.
    /// </summary>
    [SerializeField] private float _chasingSpeedMultiplier = 2f;

    /// <summary>
    /// Время, через которое наступит следующая атака.
    /// </summary>
    private float _nextAttackTime = 0f;

    /// <summary>
    /// Компонент navMeshAgent.
    /// </summary>
    private NavMeshAgent _navMeshAgent;

    /// <summary>
    /// Текущее состояние врага.
    /// </summary>
    private State _currentState;

    /// <summary>
    /// Время, в течение которого бродит враг.
    /// </summary>
    private float _roamingTimer;

    /// <summary>
    /// Точка, к которой движется враг.
    /// </summary>
    private Vector3 _roamPosition;

    /// <summary>
    /// Начальная позиция врага.
    /// </summary>
    private Vector3 _startingPosition;

    /// <summary>
    /// Скорость брождения.
    /// </summary>
    private float _roamingSpeed;

    /// <summary>
    /// Скорость преследования.
    /// </summary>
    private float _chasingSpeed;

    /// <summary>
    /// Время, когда должна произойти следующая проверка направления движения.
    /// </summary>
    private float _nextCheckDirectionTime = 0f;

    /// <summary>
    /// Время, которое определяет как часто должна проходить проверка направления движения.
    /// </summary>
    private float _checkDirectionDuration = 0.1f;

    /// <summary>
    /// Последняя позиция врага.
    /// </summary>
    private Vector3 _lastPosition;

    /// <summary>
    /// Хранит состояни врага.
    /// </summary>
    private enum State
    {
        Idle,
        Roaming,
        Chasing,
        Attacking,
        Death
    }

    /// <summary>
    /// Возвращает флаг, указывающий бежит ли враг.
    /// </summary>
    public bool IsRunning
    {
        get
        {
            if (_navMeshAgent.velocity == Vector3.zero)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }

    /// <summary>
    /// Событие атаки врага.
    /// </summary>
    public event EventHandler OnEnemyAttack;

    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _navMeshAgent.updateRotation = false;
        _navMeshAgent.updateUpAxis = false;
        _currentState = _startingState;

        _roamingSpeed = _navMeshAgent.speed;
        _chasingSpeed = _navMeshAgent.speed * _chasingSpeedMultiplier;
    }

    private void Update()
    {
        StateHandler();
        MovementDirectionHandler();
    }

    /// <summary>
    /// Обрабатывает состояния врага.
    /// </summary>
    private void StateHandler()
    {
        switch (_currentState)
        {
            case State.Roaming:
                _roamingTimer -= Time.deltaTime;
                if (_roamingTimer < 0)
                {
                    Roaming();
                    _roamingTimer = _roamingTimerMax;
                }

                CheckAndChangeCurrentState();
                break;
            case State.Chasing:
                ChasingTarget();
                CheckAndChangeCurrentState();
                break;
            case State.Attacking:
                AttackingTarget();
                CheckAndChangeCurrentState();
                break;
            case State.Death:
                break;
            default:
            case State.Idle:
                break;
        }
    }

    /// <summary>
    /// Проверяет текущее состояние и меняет его.
    /// </summary>
    private void CheckAndChangeCurrentState()
    {
        float distanceToPlayer = Vector3.Distance(transform.position,
            Player.Instance.transform.position);
        State newState = State.Roaming;

        if (_isChasingEnemy)
        {
            if(distanceToPlayer <= _chasingDistance)
            {
                newState = State.Chasing;
            }
        }
        
        if (_isAttackingEnemy)
        {
            if (distanceToPlayer <= _attackingDistance)
            {
                newState = State.Attacking;
            }
        }

        if (newState != _currentState)
        {
            if (newState == State.Chasing)
            {
                _navMeshAgent.ResetPath();
                _navMeshAgent.speed = _chasingSpeed;
            }
            else if(newState == State.Roaming)
            {
                _roamingTimer = 0f;
                _navMeshAgent.speed = _roamingSpeed;
            }
            else if (newState == State.Attacking)
            {
                _navMeshAgent.ResetPath();
            }
            _currentState = newState;
        }
    }

    /// <summary>
    /// Вызывает атаку врага через определенные промежутки времени.
    /// </summary>
    private void AttackingTarget()
    {
        if (Time.time > _nextAttackTime)
        {
            OnEnemyAttack?.Invoke(this, EventArgs.Empty);

            _nextAttackTime = Time.time + _attackRate;
        }

    }

    /// <summary>
    /// Вычисляет, достаточное ли расстояние до игрока, чтобы начать преследование.
    /// </summary>
    private void ChasingTarget()
    {
        _navMeshAgent.SetDestination(Player.Instance.transform.position);
    }

    /// <summary>
    /// Описывает брождение врага.
    /// </summary>
    private void Roaming()
    {
        _startingPosition = transform.position;
        _roamPosition = GetRoamingPosition();
        _navMeshAgent.SetDestination(_roamPosition);
    }

    /// <summary>
    /// Задает точку, к которой будет двигатсья враг во время процесса брождения.
    /// </summary>
    /// <returns>Координаты точки в виде вектора, к торой будет двигаться врга во время брождения.</returns>
    private Vector3 GetRoamingPosition()
    {
        return _startingPosition + Utils.GetRandomDir() * UnityEngine.Random.Range(_roamingDistanceMin
            , _roamingDistanceMax);
    }

    /// <summary>
    /// Делает так, чтобы врга смотрел в ту сторону, в которую он идет.
    /// </summary>
    /// <param name="sourcePosition">Исходная позиция.</param>
    /// <param name="targetPosition">Позиция игрока.</param>
    private void ChangeFacingDirection(Vector3 sourcePosition, Vector3 targetPosition)
    {
        if (sourcePosition.x > targetPosition.x)
        {
            transform.rotation = Quaternion.Euler(0, -180, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    /// <summary>
    /// Обрабатывает направление движения.
    /// </summary>
    private void MovementDirectionHandler()
    {
        if (Time.time > _nextCheckDirectionTime)
        {
            if (IsRunning)
            {
                ChangeFacingDirection(_lastPosition, transform.position);
            }
            else if(_currentState == State.Attacking)
            {
                ChangeFacingDirection(transform.position, Player.Instance.transform.position);
            }

            _lastPosition = transform.position;
            _nextCheckDirectionTime = Time.time + _checkDirectionDuration;
        }
    }

    /// <summary>
    /// Задает скорость анимации брождения.
    /// </summary>
    /// <returns>Скорость анимации. Представленно в виде float.</returns>
    public float GetRoamingAnimationSpeed()
    {
        return _navMeshAgent.speed / _roamingSpeed;
    }
}
