/// <summary>
/// Хранит индивидуальные характеристики личности существа.
/// Значения принадлежат конкретному экземпляру существа
/// и не разделяются с другими существами того же вида.
/// </summary>
public class CreaturePersonality
{
    /// <summary>
    /// Уровень агрессивности существа в диапазоне от 0 до 1.
    /// </summary>
    public float Aggression { get; }

    /// <summary>
    /// Уровень пугливости существа в диапазоне от 0 до 1.
    /// </summary>
    public float Fearfulness { get; }

    /// <summary>
    /// Уровень любопытства существа в диапазоне от 0 до 1.
    /// </summary>
    public float Curiosity { get; }

    /// <summary>
    /// Создаёт личность с заданными характеристиками.
    /// </summary>
    public CreaturePersonality(
        float aggression,
        float fearfulness,
        float curiosity)
    {
        Aggression = aggression;
        Fearfulness = fearfulness;
        Curiosity = curiosity;
    }
}
