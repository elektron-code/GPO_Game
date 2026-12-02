using System;
using UnityEngine;

/// <summary>
/// Оценивает, находится ли цель в диапазоне дистанции,
/// необходимом для перехода к атаке или продолжения атаки.
///
/// Использует разные пороги в зависимости от текущего состояния,
/// обеспечивая гистерезис между атакой и преследованием.
/// </summary>
[CreateAssetMenu(
    fileName = "AttackRangeConsideration",
    menuName = "Creatures/Utility AI/Considerations/Attack Range")]
public class AttackRangeConsideration : ConsiderationDefinition
{
    [SerializeField, Min(0f)]
    private float _entryBuffer = 0.3f;

    [SerializeField]
    private bool _inverse;

    public override float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState)
    {
        if (context.TargetProvider == null ||
            !context.TargetProvider.HasTarget ||
            context.Definition == null)
            return 0f;

        float attackDistance = context.Definition.AttackDistance;

        if (attackDistance <= 0f)
            return 0f;

        float distance = Vector2.Distance(
            context.Movement.Position,
            context.TargetProvider.TargetPosition);

        bool isAttacking = currentState != null &&
            currentState.Id.IndexOf(
                "attack",
                StringComparison.OrdinalIgnoreCase) >= 0;

        float threshold = isAttacking
            ? attackDistance
            : Mathf.Max(0f, attackDistance - _entryBuffer);

        bool isInRange = distance <= threshold;

        float score = isInRange ? 1f : 0f;

        return _inverse ? 1f - score : score;
    }
}
