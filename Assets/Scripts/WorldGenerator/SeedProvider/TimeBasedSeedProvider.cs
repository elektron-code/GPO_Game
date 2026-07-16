using System;

public class TimeBasedSeedProvider : ISeedProvider
{
    private int _currentSeed;

    public int CurrentSeed => _currentSeed;

    public TimeBasedSeedProvider()
    {
        // Инициализация с дефолтным Seed
        _currentSeed = GenerateSeed();
    }

    /// <summary>
    /// Генерирует новый Seed на основе системного времени.
    /// </summary>
    public int GenerateSeed()
    {
        // Берём текущее время в тиках 
        long ticks = DateTime.Now.Ticks;

        // Берём хеш от времени и ID процесса для уникальности
        int processId = System.Diagnostics.Process.GetCurrentProcess().Id;

        // Комбинируем время и ID процесса
        int seed = (int)((ticks ^ processId) & int.MaxValue);

        // Если Seed = 0, добавляем случайное число
        if (seed == 0)
            seed = new Random().Next(1, int.MaxValue);

        _currentSeed = seed;
        return seed;
    }

    /// <summary>
    /// Устанавливает заданный Seed.
    /// </summary>
    public void SetSeed(int seed)
    {
        if (!IsValidSeed(seed))
        {
            throw new ArgumentException($"Invalid seed: {seed}. Seed must be between 1 and {int.MaxValue}");
        }

        _currentSeed = seed;
        // Переинициализируем Random с новым Seed
        // (если нужно, можно хранить отдельный Random для генерации мира)
    }

    /// <summary>
    /// Проверяет валидность Seed.
    /// </summary>
    public bool IsValidSeed(int seed)
    {
        return seed > 0 && seed <= int.MaxValue;
    }

    /// <summary>
    /// Создаёт Random с текущим Seed.
    /// </summary>
    public Random GetRandom()
    {
        return new Random(_currentSeed);
    }
}
