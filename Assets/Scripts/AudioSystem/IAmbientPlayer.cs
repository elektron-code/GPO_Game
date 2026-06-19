/// <summary>
/// Управление звуками окружения в игре.
/// Обеспечивает воспроизведение фоновых атмосферных звуков:
/// ветер, шум леса, ручей, насекомые и т.д.
/// </summary>
public interface IAmbientPlayer
{
    /// <summary>
    /// Воспроизвести звук окружения.
    /// Обычно используется один звук на локацию, с плавным переходом при смене зоны.
    /// </summary>
    /// <param name="ambientId">Идентификатор звука из AudioConfig</param>
    /// <param name="volume">Громкость от 0 до 1 (опционально, по умолчанию 1)</param>
    void PlayAmbient(string ambientId, float volume = 1f);

    /// <summary>
    /// Остановить звук окружения.
    /// Используется при выходе из локации или смене зоны.
    /// </summary>
    void StopAmbient();

    /// <summary>
    /// Установить громкость звуков окружения.
    /// Значение сохраняется отдельно от мастер-громкости и других категорий.
    /// </summary>
    /// <param name="volume">Громкость от 0 до 1</param>
    void SetAmbientVolume(float volume);

    /// <summary>
    /// Получить текущую громкость звуков окружения.
    /// Возвращает значение от 0 до 1.
    /// </summary>
    float GetAmbientVolume();
}