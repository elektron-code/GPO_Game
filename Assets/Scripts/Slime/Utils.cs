using UnityEngine;

namespace Alchemist.Utils
{
    /// <summary>
    /// Утилиты.
    /// </summary>
    public static class Utils
    {
        /// <summary>
        /// Задает случайную точку в определенной области.
        /// </summary>
        /// <returns>Вектор с координатами точки.</returns>
        public static Vector3 GetRandomDir()
        {
            return new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        }
    }
}

