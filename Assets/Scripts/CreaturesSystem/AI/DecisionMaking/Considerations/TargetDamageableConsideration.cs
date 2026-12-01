using UnityEngine;

/// <summary>
/// Оценивает, можно ли нанести урон текущей цели,
/// то есть имеет ли она интерфейс IDamageable.
/// </summary>
[CreateAssetMenu(
    fileName = "TargetDamageableConsideration",
    menuName = "Creatures/Utility AI/Considerations/Target Damageable")]
public class TargetDamageableConsideration : ConsiderationDefinition
{
    public override float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState)
    {
        if (context.TargetProvider == null ||
            !context.TargetProvider.HasTarget)
            return 0f;

        Entity target = context.TargetProvider.Target;

        if (target == null)
            return 0f;

        IDamageable damageable =
            target.GetComponentInParent<IDamageable>();

        if (damageable == null)
        {
            damageable =
                target.GetComponentInChildren<IDamageable>();
        }

        return damageable != null ? 1f : 0f;
    }
}