using UnityEngine;

/// <summary>
/// Управление звуковыми эффектами в игре.
/// Обеспечивает воспроизведение коротких звуков (удары, шаги, интерфейс)
/// в 2D (без привязки) или 3D (с привязкой к позиции в мире).
/// Поддерживает как однократные, так и зацикленные звуки.
/// </summary>
public interface ISFXPlayer
{
    // ===== Однократные звуки =====

    /// <summary>
    /// Воспроизвести 2D звуковой эффект (без привязки к позиции).
    /// Используется для звуков UI, интерфейса, уведомлений.
    /// </summary>
    /// <param name="sfxId">Идентификатор звука из AudioConfig</param>
    /// <param name="volume">Громкость от 0 до 1 (опционально, по умолчанию 1)</param>
    /// <param name="pitch">Высота тона от 0.5 до 2 (опционально, по умолчанию 1)</param>
    void PlaySFX(string sfxId, float volume = 1f, float pitch = 1f);

    /// <summary>
    /// Воспроизвести 3D звуковой эффект в определённой позиции мира.
    /// Используется для звуков, исходящих от объектов: враги, предметы, окружение.
    /// Громкость зависит от расстояния до игрока (3D-позиционирование).
    /// </summary>
    /// <param name="sfxId">Идентификатор звука из AudioConfig</param>
    /// <param name="position">Позиция в мировых координатах, где должен прозвучать звук</param>
    /// <param name="volume">Громкость от 0 до 1 (опционально, по умолчанию 1)</param>
    /// <param name="pitch">Высота тона от 0.5 до 2 (опционально, по умолчанию 1)</param>
    void PlaySFX(string sfxId, Vector3 position, float volume = 1f, float pitch = 1f);

    // ===== Зацикленные звуки =====

    /// <summary>
    /// Воспроизвести зацикленный звук, привязанный к объекту.
    /// Звук будет следовать за объектом и автоматически позиционироваться.
    /// Используется для шагов, работающих механизмов, огня и т.д.
    /// </summary>
    /// <param name="sfxId">Идентификатор звука из AudioConfig</param>
    /// <param name="parent">Объект, за которым будет следовать звук</param>
    /// <param name="volume">Громкость от 0 до 1</param>
    /// <returns>AudioSource для управления (остановки) звуком</returns>
    AudioSource PlayLoopingSFX(string sfxId, Transform parent, float volume = 1f);

    /// <summary>
    /// Воспроизвести зацикленный звук в фиксированной позиции.
    /// Используется для статичных источников: водопады, фонтаны, костры.
    /// </summary>
    /// <param name="sfxId">Идентификатор звука из AudioConfig</param>
    /// <param name="position">Фиксированная позиция в мире</param>
    /// <param name="volume">Громкость от 0 до 1</param>
    /// <returns>AudioSource для управления (остановки) звуком</returns>
    AudioSource PlayLoopingSFX(string sfxId, Vector3 position, float volume = 1f);

    /// <summary>
    /// Остановить зацикленный звук и освободить ресурсы.
    /// Передайте AudioSource, который был получен от PlayLoopingSFX.
    /// </summary>
    /// <param name="source">AudioSource для остановки</param>
    void StopLoopingSFX(AudioSource source);

    /// <summary>
    /// Остановить ВСЕ звуковые эффекты (кроме музыки и окружения).
    /// Используется при паузе, выходе в меню или экстренной остановке.
    /// </summary>
    void StopAllSFX();

    // ===== Настройки громкости =====

    /// <summary>
    /// Установить громкость всех звуковых эффектов.
    /// Значение сохраняется отдельно от мастер-громкости и других категорий.
    /// </summary>
    /// <param name="volume">Громкость от 0 до 1</param>
    void SetSFXVolume(float volume);

    /// <summary>
    /// Получить текущую громкость звуковых эффектов.
    /// Возвращает значение от 0 до 1.
    /// </summary>
    float GetSFXVolume();
}