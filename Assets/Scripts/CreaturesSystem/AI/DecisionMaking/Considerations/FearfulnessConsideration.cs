using UnityEngine;

/// <summary>
/// Оценивает целесообразность действия с учётом пугливости существа.
/// </summary>
[CreateAssetMenu(
    fileName = "FearfulnessConsideration",
    menuName = "Creatures/Utility AI/Considerations/Fearfulness")]
public class FearfulnessConsideration : ConsiderationDefinition
{
    [SerializeField]
    private bool _inverse;

    /// <summary>
    /// Вычисляет оценку на основе уровня пугливости существа.
    /// </summary>
    /// <param name="context">Контекст существа.</param>
    /// <param name="currentState">Текущее состояние существа.</param>
    /// <returns>Оценка фактора в диапазоне от 0 до 1.</returns>
    public override float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState)
    {
        float value = context.Personality.Fearfulness;

        return _inverse ? 1f - value : value;
    }
}