using System.Collections.Generic;
using UnityEngine;

public static class SpriteProvider 
{
    private static Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

    /// <summary>
    /// Возвращает спрайт по пути. Если спрайт уже был загружен, возвращает из кеша.
    /// </summary>
    public static Sprite GetSprite(string path)
    {
        // Проверяем на null или пустую строку
        if (string.IsNullOrEmpty(path))
        {
            return null;
        }

        // Проверяем кеш
        if (_cache.TryGetValue(path, out Sprite cachedSprite))
        {
            return cachedSprite;
        }

        // Загружаем спрайт
        Sprite loadedSprite = Resources.Load<Sprite>(path);

        if (loadedSprite != null)
        {
            // Сохраняем в кеш
            _cache[path] = loadedSprite;
        }
        else
        {
            Debug.LogWarning($"[SpriteProvider] Sprite not found at path: {path}");
        }

        return loadedSprite;
    }
}
