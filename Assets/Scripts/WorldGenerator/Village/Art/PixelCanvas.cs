using UnityEngine;

/// <summary>
/// Маленький «холст» для рисования пиксель-арта из кода. Начало координат — левый нижний угол.
/// </summary>
public class PixelCanvas
{
    public readonly int Width;
    public readonly int Height;
    private readonly Color32[] _pixels;

    public PixelCanvas(int width, int height)
    {
        Width = width;
        Height = height;
        _pixels = new Color32[width * height];
    }

    public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

    public void Set(int x, int y, Color color)
    {
        if (InBounds(x, y)) _pixels[y * Width + x] = color;
    }

    public Color32 Get(int x, int y) => InBounds(x, y) ? _pixels[y * Width + x] : default;

    public bool IsOpaque(int x, int y) => InBounds(x, y) && _pixels[y * Width + x].a > 0;

    public void Fill(int x, int y, int width, int height, Color color)
    {
        for (int ix = x; ix < x + width; ix++)
            for (int iy = y; iy < y + height; iy++)
                Set(ix, iy, color);
    }

    public void Outline(int x, int y, int width, int height, Color color)
    {
        for (int ix = x; ix < x + width; ix++)
        {
            Set(ix, y, color);
            Set(ix, y + height - 1, color);
        }
        for (int iy = y; iy < y + height; iy++)
        {
            Set(x, iy, color);
            Set(x + width - 1, iy, color);
        }
    }

    /// <summary>Обводит контуром все непрозрачные пиксели (контур рисуется только на прозрачных соседях).</summary>
    public void OutlineShape(Color color)
    {
        var copy = (Color32[])_pixels.Clone();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (copy[y * Width + x].a > 0) continue;
                if (HasOpaqueNeighbour(copy, x, y)) _pixels[y * Width + x] = color;
            }
        }
    }

    private bool HasOpaqueNeighbour(Color32[] source, int x, int y)
    {
        return Opaque(source, x + 1, y) || Opaque(source, x - 1, y) || Opaque(source, x, y + 1) || Opaque(source, x, y - 1);
    }

    private bool Opaque(Color32[] source, int x, int y)
    {
        return InBounds(x, y) && source[y * Width + x].a > 0;
    }

    public Sprite ToSprite(Vector2 pivot, float pixelsPerUnit = 16f)
    {
        var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixels32(_pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, Width, Height), pivot, pixelsPerUnit);
    }

    /// <summary>Детерминированный шум 0..1 по координатам и seed.</summary>
    public static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1442695041);
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFF) / 65535f;
        }
    }

    public static Color Rgb(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f, 1f);

    public static Color Shade(Color color, float factor) =>
        new Color(Mathf.Clamp01(color.r * factor), Mathf.Clamp01(color.g * factor), Mathf.Clamp01(color.b * factor), color.a);
}
