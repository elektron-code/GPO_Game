using UnityEngine;

/// <summary>
/// Оценивает целесообразность действия в зависимости от расстояния до текущей цели.
/// </summary>
[CreateAssetMenu(
    fileName = "TargetDistanceConsideration",
    menuName = "Creatures/Utility AI/Considerations/Target Distance")]
public class TargetDistanceConsideration : ConsiderationDefinition
{
    [SerializeField]
    private AnimationCurve _distanceCurve =
        AnimationCurve.Linear(0f, 1f, 1f, 0f);

    /// <summary>
    /// Вычисляет оценку на основе нормализованного расстояния до цели.
    /// </summary>
    /// <param name="context">Контекст существа.</param>
    /// <param name="currentState">Текущее состояние существа.</param>
    /// <returns>Оценка расстояния в диапазоне от 0 до 1.</returns>
    public override float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState)
    {
        if (context.TargetProvider == null ||
            !context.TargetProvider.HasTarget ||
            context.Movement == null ||
            context.Definition == null)
        {
            return 0f;
        }

        float maxDistance = context.Definition.ChaseDistance;

        if (maxDistance <= 0f)
            return 0f;

        float distance = Vector2.Distance(
            context.Movement.Position,
            context.TargetProvider.TargetPosition);

        float normalizedDistance = Mathf.Clamp01(distance / maxDistance);

        return Mathf.Clamp01(_distanceCurve.Evaluate(normalizedDistance));
    }
}