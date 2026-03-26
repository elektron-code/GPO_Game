using UnityEngine;

/// <summary>
/// Хранит настройки цветов для квестов.
/// </summary>
public static class QuestColorSettings
{
    /// <summary>
    /// Возвращает и задает цвет для принятого квеста. 
    /// </summary>
    public static string NormalColor { get; set; } = "#FFFFFF";

    /// <summary>
    /// Возвращает и задает цвет для квеста с выполнеными условиями.
    /// </summary>
    public static string ReadyToHandInColor { get; set; } = "#00FF00";

    /// <summary>
    /// Возвращает и задает цвет для выполненного шага квеста. 
    /// </summary>
    public static string CompletedColor { get; set; } = "#787878";
}
