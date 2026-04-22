using UnityEngine;

/// <summary>
/// Предоставляет вспомогательные методы для
/// манипуляций с UI квестовой системы.
/// </summary>
public static class QuestUIHelper
{
    /// <summary>
    /// Изменяет цвет текста прогресса в зависимости от
    /// состояния квеста.
    /// </summary>
    /// <param name="text">Строка прогресса квеста.</param>
    /// <param name="state">Состояние квеста.</param>
    /// <returns></returns>
    public static string WrapColor(string text, QuestStepState state)
    {
        string colorHex = state switch
        {
            QuestStepState.ReadyToHandIn => QuestColorSettings.ReadyToHandInColor,
            QuestStepState.Completed => QuestColorSettings.CompletedColor,
            QuestStepState.Normal => QuestColorSettings.NormalColor
        };

        return $"<color={colorHex}>" + $"{text}" + "</color>\n";
    }
}
