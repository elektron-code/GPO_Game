using UnityEngine;

/// <summary>
/// Оценивает, завершилось ли текущее состояние существа.
/// Используется действиями, которые должны дождаться естественного завершения предыдущего состояния.
/// </summary>
[CreateAssetMenu(
    fileName = "ActionFinishedConsideration",
    menuName = "Creatures/Utility AI/Considerations/Action Finished")]
public class ActionFinishedConsideration : ConsiderationDefinition
{
    /// <summary>
    /// Возвращает максимальную оценку, если текущее состояние завершено.
    /// </summary>
    /// <param name="context">Контекст существа.</param>
    /// <param name="currentState">Текущее состояние существа.</param>
    /// <returns>1, если состояние завершено, иначе 0.</returns>
    public override float Evaluate(
        CreatureStateContext context,
        ICreatureState currentState)
    {
        return currentState != null && currentState.IsFinished ? 1f : 0f;
    }
}