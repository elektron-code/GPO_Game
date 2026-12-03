using System;

public enum DayPhase
{
    Morning,
    Day,
    Evening,
    Night
}

public enum WeatherKind
{
    Clear,
    Cloudy,
    Rain,
    Storm,
    Fog,
    Snow
}

/// <summary>
/// Состояние мира, от которого зависят реплики: время суток, погода и день.
/// </summary>
public class DialogueContext
{
    public DayPhase Phase = DayPhase.Day;
    public WeatherKind Weather = WeatherKind.Clear;
    public int Day = 1;
}

/// <summary>
/// Точка подключения мира к диалогам. Система погоды и времени суток подставляет сюда свой источник,
/// без него диалоги работают с ясным днём.
/// </summary>
public static class DialogueWorld
{
    public static Func<DialogueContext> ContextProvider;

    public static DialogueContext GetContext()
    {
        return ContextProvider != null ? ContextProvider() : new DialogueContext();
    }
}
