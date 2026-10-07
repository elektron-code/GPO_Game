using UnityEngine;

/// <summary>
/// Строит текстуру карты мира по данным WorldContext (1 клетка = 1 пиксель).
/// </summary>
public static class WorldMapTextureBuilder
{
    /// <summary>
    /// Создаёт (или перезаписывает переданную) текстуру карты.
    /// </summary>
    /// <param name="context">Данные сгенерированного мира.</param>
    /// <param name="emptyColor">Цвет клеток, где нет ни одного слоя.</param>
    /// <param name="heightShading">Сила затемнения/осветления по высоте (0 — без рельефа).</param>
    /// <param name="objectColor">Цвет клеток с размещёнными объектами (alpha = сила смешивания, 0 — не рисовать).</param>
    /// <param name="texture">Существующая текстура для переиспользования.</param>
    public static Texture2D Build(WorldContext context, Color emptyColor, float heightShading,
        Color objectColor, Texture2D texture = null)
    {
        int size = context.Size;

        if (texture == null || texture.width != size || texture.height != size)
        {
            if (texture != null) Object.Destroy(texture);

            texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "WorldMap"
            };
        }

        var pixels = new Color32[size * size];
        var layers = context.Layers;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int layerIdx = context.LayerMap[x, y];

                Color color = layers != null && layerIdx >= 0 && layerIdx < layers.Count
                    ? layers[layerIdx].MapColor
                    : emptyColor;

                // Рельеф: чем выше клетка, тем светлее
                if (heightShading > 0f)
                {
                    float shade = Mathf.Lerp(1f - heightShading, 1f + heightShading, context.HeightMap[x, y]);
                    color = new Color(color.r * shade, color.g * shade, color.b * shade, color.a);
                }

                if (objectColor.a > 0f && !string.IsNullOrEmpty(context.PlacedMap[x, y]))
                {
                    color = Color.Lerp(color, objectColor, objectColor.a);
                }

                color.a = 1f;
                pixels[y * size + x] = color;
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        return texture;
    }
}
