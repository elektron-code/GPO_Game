
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Состояние атаки ближнего боя.
///
/// Существо остаётся на месте и наносит периодический урон
/// всем подходящим IDamageable в секторе атаки.
/// Союзники и собственная сущность исключаются.
/// </summary>
public class MeleeAttackState : ICreatureState
{
    private readonly CreatureStateContext _context;

    private readonly HashSet<IDamageable> _uniqueTargets = new();

    private readonly List<IDamageable> _targets = new();

    private Entity _selfEntity;

    private float _attackTimer;

    private bool _hasTargets;

    private float _nextAttackTime;

    public string Id => "melee_attack";

    /// <summary>
    /// Состояние завершается, когда в зоне атаки
    /// больше нет подходящих целей.
    /// </summary>
    public bool IsFinished => !_hasTargets;

    public MeleeAttackState(CreatureStateContext context)
    {
        _context = context;

        _selfEntity = context.Creature.GetComponent<Entity>();
    }

    /// <summary>
    /// Подготавливает существо к атаке и выполняет первый удар.
    /// </summary>
    public void Enter()
    {
        _context.Navigation.Stop();
        _context.Movement.Stop();

        UpdateTargets();
        TryAttack();
    }

    /// <summary>
    /// Проверяет зону атаки и выполняет удар,
    /// когда наступает время следующей атаки.
    /// </summary>
    public void Tick(float deltaTime)
    {
        UpdateTargets();
        TryAttack();
    }

    /// <summary>
    /// Останавливает движение при выходе из состояния.
    /// </summary>
    public void Exit()
    {
        _context.Navigation.Stop();
        _context.Movement.Stop();
    }

    /// <summary>
    /// Обновляет список подходящих целей в секторе атаки.
    /// </summary>
    private void UpdateTargets()
    {
        _targets.Clear();
        _uniqueTargets.Clear();

        Vector2 origin = _context.Movement.Position;

        float radius = _context.Definition.AttackDistance;

        Collider2D[] colliders =
            Physics2D.OverlapCircleAll(origin, radius);

        foreach (Collider2D hit in colliders)
        {
            if (hit == null)
                continue;

            Entity targetEntity =
                hit.GetComponentInParent<Entity>();

            // Исключаем собственную сущность.
            if (targetEntity != null &&
                targetEntity == _selfEntity)
                continue;

            IDamageable damageable =
                hit.GetComponentInParent<IDamageable>();

            // Если IDamageable расположен на дочернем объекте
            // сущности, ищем его внутри Entity.
            if (damageable == null && targetEntity != null)
            {
                damageable =
                    targetEntity.GetComponentInChildren<IDamageable>();
            }

            // Если Entity отсутствует, проверяем дочерние
            // компоненты самого объекта с коллайдером.
            if (damageable == null)
            {
                damageable =
                    hit.GetComponentInChildren<IDamageable>();
            }

            if (damageable == null)
                continue;

            // Проверяем, не была ли цель уже обработана.
            if (_uniqueTargets.Contains(damageable))
                continue;

            // Не атакуем союзников.
            if (targetEntity != null &&
                _context.RelationshipResolver.GetRelation(targetEntity)
                    == Relation.Ally)
                continue;

            if (!IsInsideAttackAngle(origin, hit))
                continue;

            // Добавляем цель только после всех проверок.
            _uniqueTargets.Add(damageable);
            _targets.Add(damageable);
        }

        _hasTargets = _targets.Count > 0;
    }

    /// <summary>
    /// Проверяет, находится ли коллайдер внутри угла атаки.
    /// </summary>
    private bool IsInsideAttackAngle(
        Vector2 origin,
        Collider2D target)
    {
        float attackAngle = _context.Definition.AttackAngle;

        if (attackAngle >= 360f)
            return true;

        Vector2 closestPoint = target.ClosestPoint(origin);

        Vector2 direction = closestPoint - origin;

        // Если точка цели совпадает с центром атаки,
        // она находится непосредственно в зоне поражения.
        if (direction.sqrMagnitude <= 0.0001f)
            return true;

        Vector2 facingDirection = _context.Facing.Direction;

        if (facingDirection.sqrMagnitude <= 0.0001f)
            return false;

        float angle = Vector2.Angle(
            facingDirection,
            direction);

        return angle <= attackAngle * 0.5f;
    }

    /// <summary>
    /// Наносит урон всем найденным подходящим целям.
    /// </summary>
    private void PerformAttack()
    {
        foreach (IDamageable target in _targets)
        {
            if (target == null)
                continue;

            target.TakeDamage(_context.Definition.AttackDamage);
        }
    }

    /// <summary>
    /// Наносит удар, если интервал AttackSpeed уже прошёл
    /// и в зоне поражения есть подходящие цели.
    /// </summary>
    private void TryAttack()
    {
        if (!_hasTargets)
            return;

        if (Time.time < _nextAttackTime)
            return;

        PerformAttack();

        _nextAttackTime = Time.time + _context.Definition.AttackSpeed;
    }
}
