using UnityEngine;

/// <summary>
/// Тип погоды (для игровой логики, UI и т.п.). Определяется по WeatherState.
/// </summary>
public enum WeatherType
{
    Clear,
    Cloudy,
    Rain,
    Storm,
    Fog,
    Snow
}

/// <summary>
/// Непрерывное состояние погоды. Все значения 0..1, кроме Wind (-1..1, знак — направление).
/// </summary>
[System.Serializable]
public struct WeatherState
{
    public float Clouds;
    public float Rain;
    public float Snow;
    public float Fog;
    public float Storm;
    public float Wind;

    public static WeatherState Lerp(WeatherState a, WeatherState b, float t)
    {
        return new WeatherState
        {
            Clouds = Mathf.Lerp(a.Clouds, b.Clouds, t),
            Rain = Mathf.Lerp(a.Rain, b.Rain, t),
            Snow = Mathf.Lerp(a.Snow, b.Snow, t),
            Fog = Mathf.Lerp(a.Fog, b.Fog, t),
            Storm = Mathf.Lerp(a.Storm, b.Storm, t),
            Wind = Mathf.Lerp(a.Wind, b.Wind, t)
        };
    }

    /// <summary>
    /// Определяет преобладающий тип погоды.
    /// </summary>
    public WeatherType Classify()
    {
        if (Storm > 0.5f) return WeatherType.Storm;
        if (Snow > 0.4f) return WeatherType.Snow;
        if (Rain > 0.4f) return WeatherType.Rain;
        if (Fog > 0.5f) return WeatherType.Fog;
        if (Clouds > 0.5f) return WeatherType.Cloudy;
        return WeatherType.Clear;
    }

    /// <summary>
    /// Типовое состояние для принудительно заданной погоды.
    /// </summary>
    public static WeatherState For(WeatherType type)
    {
        switch (type)
        {
            case WeatherType.Cloudy: return new WeatherState { Clouds = 0.8f, Wind = 0.2f };
            case WeatherType.Rain: return new WeatherState { Clouds = 1f, Rain = 0.8f, Wind = -0.3f };
            case WeatherType.Storm: return new WeatherState { Clouds = 1f, Rain = 1f, Storm = 1f, Wind = -0.9f };
            case WeatherType.Fog: return new WeatherState { Clouds = 0.5f, Fog = 1f };
            case WeatherType.Snow: return new WeatherState { Clouds = 0.8f, Snow = 0.8f, Wind = -0.2f };
            default: return new WeatherState();
        }
    }
}
