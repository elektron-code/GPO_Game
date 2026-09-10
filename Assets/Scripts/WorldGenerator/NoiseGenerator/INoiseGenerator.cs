using UnityEngine;

/// <summary>
/// Генератор шума для создания карт высот.
/// </summary>
public interface INoiseGenerator
{
    /// <summary>
    /// Генерирует карту шума с заданными параметрами.
    /// </summary>
    /// <param name="width">Размер по горизонтали.</param>
    /// <param name="height">Размер по вертикали.</param>
    /// <param name="scale">Масштаб деталей на карте.</param>
    /// <param name="seed">Зерно генерации.</param>
    /// <param name="octaves">Количество слоёв шума.</param>
    /// <param name="persistence">Насколько сильно каждая следующая октава влияет на карту.</param>
    /// <param name="lacunarity">Насколько увеличивается частота с каждой октавой.</param>
    /// <param name="offset">Смещение в координатах.</param>
    /// <returns></returns>
    float[,] GenerateNoiseMap(
        int width,  
        int height,
        float scale,
        int seed,
        int octaves,
        float persistence,
        float lacunarity,
        Vector2 offset
    );
}