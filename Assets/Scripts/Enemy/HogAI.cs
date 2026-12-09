using Alchemist.Utils;
using System;
using UnityEditor.AI;
using UnityEngine;
using UnityEngine.AI;

public class HogAI : MonoBehaviour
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

    // ========== НОВЫЕ ПАРАМЕТРЫ ДЛЯ ЗАРЯЖАЮЩЕГОСЯ ВРАГА ==========
    [Header("Charge Enemy Settings")]
    [SerializeField] private bool _isChargeEnemy = true;
    [SerializeField] private float _chargePreparationTime = 2f;
    [SerializeField] private float _chargeCooldown = 5f;
    [SerializeField] private float _chargeSpeedMultiplier = 3f;
    [SerializeField] private float _stopChasingDistance = 8f;
    // ========== КОНЕЦ НОВЫХ ПАРАМЕТРОВ ==========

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

    // ========== ПЕРЕМЕННЫЕ ДЛЯ ЗАРЯЖАЮЩЕГОСЯ ВРАГА ==========
    private float _chargeTimer;           // Таймер подготовки к заряду
    private float _chargeCooldownTimer;   // Таймер перезарядки после заряда
    private Vector3 _chargeTargetPosition; // Позиция, куда будет совершен заряд
    private float _originalSpeed;         // Оригинальная скорость врага
    private bool _isCharging = false;     // Флаг, указывающий что враг в процессе заряда

    /// <summary>
    /// Хранит состояни врага.
    /// </summary>
    public enum State
    {
        Idle,
        Roaming,
        Chasing,
        Attacking,
        Death,
        PreparingCharge,  
        Charging          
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
    /// Возвращает текущее состояние врага.
    /// </summary>
    public State CurrentState => _currentState;

    /// <summary>
    /// Событие атаки врага.
    /// </summary>
    public event EventHandler OnEnemyAttack;

    /// <summary>
    /// Событие начала подготовки к заряду.
    /// </summary>
    public event EventHandler OnChargePreparationStart;

    /// <summary>
    /// Событие начала заряда.
    /// </summary>
    public event EventHandler OnChargeStart;

    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _navMeshAgent.updateRotation = false;
        _navMeshAgent.updateUpAxis = false;
        _currentState = _startingState;

        _roamingSpeed = _navMeshAgent.speed;
        _chasingSpeed = _navMeshAgent.speed * _chasingSpeedMultiplier;
        _originalSpeed = _navMeshAgent.speed; 
    }

    private void Update()
    {
        StateHandler();
        MovementDirectionHandler();

        // Обновляем таймер перезарядки заряда
        if (_chargeCooldownTimer > 0)
        {
            _chargeCooldownTimer -= Time.deltaTime;
        }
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
            case State.PreparingCharge:
                PreparingCharge();
                CheckAndChangeCurrentState();
                break;
            case State.Charging: 
                Charging();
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

        if (_isChargeEnemy)
        {
            newState = GetStateForChargeEnemy(distanceToPlayer);
        }
        else if (_isChasingEnemy)
        {
            if (distanceToPlayer <= _chasingDistance)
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
            ChangeState(newState);
        }
    }

    /// <summary>
    ///  Определяет состояние для заряжающегося врага
    /// </summary>
    private State GetStateForChargeEnemy(float distanceToPlayer)
    {

        // Если уже в процессе заряда - не меняем состояние!
        if (_currentState == State.Charging || _currentState == State.PreparingCharge)
        {
            return _currentState;
        }

        // Если игрок слишком далеко - возвращаемся к брожению
        if (distanceToPlayer > _stopChasingDistance)
        {
            ResetChargeState();
            return State.Roaming;
        }

        // Если игрок в зоне обнаружения
        if (distanceToPlayer <= _chasingDistance)
        {
            // Если перезарядка завершена - начинаем подготовку к заряду
            if (_chargeCooldownTimer <= 0)
            {
                return State.PreparingCharge;
            }

            // Иначе просто преследуем
            return State.Chasing;
        }

        // Если игрок вне зоны обнаружения, но в зоне преследования
        if (distanceToPlayer <= _stopChasingDistance)
        {
            if (_chargeCooldownTimer <= 0)
            {
                return State.PreparingCharge;
            }
            return State.Chasing;
        }

        // Во всех остальных случаях - брожение
        return State.Roaming;
    }

    /// <summary>
    /// Сбрасывает состояние заряда при возврате к брожению.
    /// </summary>
    private void ResetChargeState()
    {
        _chargeCooldownTimer = 0f;
        _chargeTimer = 0f;
        _isCharging = false;
        _navMeshAgent.speed = _originalSpeed;
    }

    /// <summary>
    /// Меняет состояние врага с соответствующей инициализацией.
    /// </summary>
    private void ChangeState(State newState)
    {
        // Выход из предыдущего состояния
        switch (_currentState)
        {
            case State.Charging:
                _isCharging = false;
                break;
        }

        // Вход в новое состояние
        switch (newState)
        {
            case State.Chasing:
                _navMeshAgent.ResetPath();
                _navMeshAgent.speed = _chasingSpeed;
                break;
            case State.Roaming:
                _roamingTimer = 0f;
                _navMeshAgent.speed = _roamingSpeed;
                break;
            case State.Attacking:
                _navMeshAgent.ResetPath();
                break;
            case State.PreparingCharge:
                _navMeshAgent.ResetPath();
                _navMeshAgent.speed = 0f; // Останавливаемся для подготовки
                _chargeTimer = _chargePreparationTime;
                _chargeTargetPosition = Player.Instance.transform.position; // Запоминаем позицию игрока
                OnChargePreparationStart?.Invoke(this, EventArgs.Empty); // Уведомляем о начале подготовки
                //Debug.Log("Подготовка к заряду! Цель: " + _chargeTargetPosition);
                break;
            case State.Charging:
                _navMeshAgent.speed = _originalSpeed * _chargeSpeedMultiplier; // Увеличиваем скорость
                _navMeshAgent.SetDestination(_chargeTargetPosition); // Двигаемся к запомненной позиции
                _isCharging = true;
                OnChargeStart?.Invoke(this, EventArgs.Empty); // Уведомляем о начале заряда
                //Debug.Log("Заряд! Скорость: " + _navMeshAgent.speed);
                break;
        }

        _currentState = newState;
    }

    /// <summary>
    /// Подготовка к заряду.
    /// </summary>
    private void PreparingCharge()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, Player.Instance.transform.position);

        // Проверяем, не ушел ли игрок слишком далеко во время подготовки
        if (distanceToPlayer > _stopChasingDistance)
        {
            //Debug.Log("Игрок слишком далеко, отменяем подготовку");
            ResetChargeState();
            ChangeState(State.Roaming);
            return;
        }

        _chargeTimer -= Time.deltaTime;

        // Смотрим на игрока во время подготовки
        ChangeFacingDirection(transform.position, Player.Instance.transform.position);

        // Запоминаем позицию игрока в конце подготовки
        if (_chargeTimer <= 0.1f && _chargeTimer > 0)
        {
            _chargeTargetPosition = Player.Instance.transform.position;
            //Debug.Log($"Подготовка: запомнили цель = {_chargeTargetPosition}");
        }

        if (_chargeTimer <= 0)
        {
            //Debug.Log("Подготовка завершена, начинаем заряд!");
            ChangeState(State.Charging);
        }
        
      
    }

    /// <summary>
    /// Процесс заряда к целевой позиции.
    /// </summary>
    private void Charging()
    {
        // Продолжаем заряд к запомненной позиции
        _navMeshAgent.SetDestination(_chargeTargetPosition);

        //Debug.Log($"Заряд: цель={_chargeTargetPosition}, расстояние до цели={_navMeshAgent.remainingDistance}");

        if (_navMeshAgent.velocity.magnitude > 0.1f)
        {
            ChangeFacingDirection(transform.position, transform.position + _navMeshAgent.velocity);
        }

        // Завершаем заряд только когда действительно достигли цели
        if (!_navMeshAgent.pathPending && _navMeshAgent.remainingDistance <= 0.2f)
        {
            //Debug.Log("Заряд завершен - достиг цели");
            CompleteCharge();
            return;
        }

        // Если полностью остановились на достаточно долгое время
        if (_navMeshAgent.velocity.magnitude < 0.05f && _navMeshAgent.hasPath)
        {
            // Даем больше времени на "застревание" перед завершением
            StartCoroutine(CheckIfStuck());
        }
    }

    /// <summary>
    /// Проверяем действительно ли враг застрял.
    /// </summary>
    private System.Collections.IEnumerator CheckIfStuck()
    {
        yield return new WaitForSeconds(0.5f); // Ждем полсекунды

        // Если после ожидания все еще стоим на месте
        if (_navMeshAgent.velocity.magnitude < 0.1f && _currentState == State.Charging)
        {
            //Debug.Log("Заряд завершен - застрял");
            CompleteCharge();
        }
    }

    /// <summary>
    /// Завершение заряда и начало перезарядки.
    /// </summary>
    private void CompleteCharge()
    {
        _chargeCooldownTimer = _chargeCooldown;
        _isCharging = false;
        _navMeshAgent.speed = _originalSpeed;
        

        // проверяем расстояние после заряда.
        float distanceToPlayer = Vector3.Distance(transform.position, Player.Instance.transform.position);

        if (distanceToPlayer > _stopChasingDistance)
        {
            //Debug.Log("Игрок слишком далеко после заряда, идем бродить");
            ResetChargeState();
            ChangeState(State.Roaming);
        }
        else
        {
            //Debug.Log("Игрок еще близко, продолжаем преследование");
            StartCoroutine(WaitAfterCharge());
        }
    }

    /// <summary>
    /// Короткая пауза после заряда перед преследованием.
    /// </summary>
    private System.Collections.IEnumerator WaitAfterCharge()
    {
        _navMeshAgent.ResetPath();
        yield return new WaitForSeconds(0.5f); // Пауза 0.5 секунды
        ChangeState(State.Chasing);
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
        float distanceToPlayer = Vector3.Distance(transform.position, Player.Instance.transform.position);

        // Проверяем расстояние во время преследования
        if (distanceToPlayer > _stopChasingDistance)
        {
            //Debug.Log("Игрок ушел слишком далеко, прекращаем преследование");
            ResetChargeState();
            ChangeState(State.Roaming);
            return;
        }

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
            else if (_currentState == State.Attacking || _currentState == State.PreparingCharge)
            {
                // Во время атаки или подготовки к заряду смотрим на игрока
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
