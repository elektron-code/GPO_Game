/// <summary>
/// Управление адаптивным (процедурным) саундтреком.
/// Обеспечивает динамическое изменение музыки в зависимости от игровой ситуации:
/// переход между состояниями (бой/исследование/босс),
/// управление слоями музыки и интенсивностью.
/// 
/// Это расширение для будущего развития, когда базовая система будет готова.
/// Сейчас методы могут быть заглушками или возвращать значения по умолчанию.
/// </summary>
public interface IAdaptiveMusic
{
    /// <summary>
    /// Установить состояние музыки для адаптивного саундтрека.
    /// При переходе между состояниями музыка меняется плавно.
    /// </summary>
    /// <param name="state">Новое состояние (Exploring, Combat, Boss, etc.)</param>
    /// <param name="transitionTime">Время плавного перехода в секундах</param>
    void SetMusicState(MusicState state, float transitionTime = 2f);

    /// <summary>
    /// Получить текущее музыкальное состояние.
    /// </summary>
    MusicState CurrentMusicState { get; }

    /// <summary>
    /// Включить или выключить музыкальный слой.
    /// Позволяет добавлять/убирать инструменты в зависимости от ситуации:
    /// ударные в бою, соло при боссе, тишина в моменты опасности.
    /// </summary>
    /// <param name="layerId">Идентификатор слоя (Atmosphere, Melody, Percussion, etc.)</param>
    /// <param name="active">Активен ли слой</param>
    /// <param name="fadeTime">Время плавного включения/выключения</param>
    void SetMusicLayer(string layerId, bool active, float fadeTime = 1f);

    /// <summary>
    /// Установить интенсивность музыки от 0 до 1.
    /// Позволяет плавно наращивать напряжение в зависимости от ситуации:
    /// количество врагов, уровень здоровья игрока, приближение босса.
    /// </summary>
    /// <param name="intensity">Интенсивность от 0 (спокойно) до 1 (максимальное напряжение)</param>
    /// <param name="transitionTime">Время плавного перехода</param>
    void SetMusicIntensity(float intensity, float transitionTime = 1f);

    /// <summary>
    /// Получить текущую интенсивность музыки.
    /// Возвращает значение от 0 до 1.
    /// </summary>
    float GetMusicIntensity();

    /// <summary>
    /// Вызвать музыкальное событие для одноразовых изменений.
    /// Например: "victory" — победный аккорд, "danger" — сигнал опасности,
    /// "discovery" — открытие секрета.
    /// </summary>
    /// <param name="eventId">Идентификатор события</param>
    void TriggerMusicEvent(string eventId);
}