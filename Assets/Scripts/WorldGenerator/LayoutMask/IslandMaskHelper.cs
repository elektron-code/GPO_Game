using UnityEngine;

/// <summary>
/// Вспомогательный класс для генерации маски острова.
/// </summary>
public class IslandMaskHelper : IIslandMaskProvider
{
    /// <summary>
    /// Создаёт маску острова с плавным затуханием к краям.
    /// </summary>
    /// <param name="size">Размер карты (квадрат)</param>
    /// <param name="falloffPower">Степень затухания (чем выше, тем резче граница)</param>
    /// <param name="radiusMultiplier">Множитель радиуса (0.8-0.95)</param>
    public float[,] GenerateMask(
        int size,
        float falloffPower = 3f,
        float radiusMultiplier = 0.85f)
    {
        float[,] mask = new float[size, size];
        float halfSize = size / 2f;
        float radius = halfSize * radiusMultiplier;

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    new Vector2(halfSize, halfSize)
                );

                float t = Mathf.InverseLerp(0, radius, distance);
                mask[x, y] = Mathf.Lerp(1, 0, Mathf.Pow(t, falloffPower));
            }
        }

        return mask;
    }
}