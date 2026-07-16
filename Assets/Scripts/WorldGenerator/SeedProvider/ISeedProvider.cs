/// <summary>
/// Сервис для генерации и управления Seed'ами для создания мира.
/// </summary>
public interface ISeedProvider
{
    /// <summary>
    /// Генерирует новый уникальный Seed.
    /// </summary>
    int GenerateSeed();

    /// <summary>
    /// Возвращает текущий активный Seed.
    /// </summary>
    int CurrentSeed { get; }

    /// <summary>
    /// Устанавливает заданный Seed для использования.
    /// </summary>
    void SetSeed(int seed);

    /// <summary>
    /// Проверяет, является ли Seed валидным (не нулевым).
    /// </summary>
    bool IsValidSeed(int seed);
}