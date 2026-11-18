using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Процедурный пиксель-арт деревни (16 пикселей на клетку): дороги с краями и углами, дома, забор, колодец,
/// фонари, мелкий декор и интерьер дома. Нужен, пока нет нарисованных спрайтов; реальные префабы можно подставить в BuildingPreset.
/// </summary>
public static class VillageArt
{
    public const int Tile = 16;

    // Биты соседей для дорог
    public const int N = 1, NE = 2, E = 4, SE = 8, S = 16, SW = 32, W = 64, NW = 128;

    private static readonly Dictionary<int, UnityEngine.Tilemaps.Tile> RoadTiles = new Dictionary<int, UnityEngine.Tilemaps.Tile>();
    private static readonly Dictionary<int, Sprite> Sprites = new Dictionary<int, Sprite>();

    private static readonly Color Outline = PixelCanvas.Rgb(52, 36, 28);

    private static readonly Color[] WallColors =
    {
        PixelCanvas.Rgb(226, 208, 170), PixelCanvas.Rgb(196, 150, 100), PixelCanvas.Rgb(178, 178, 180),
        PixelCanvas.Rgb(184, 198, 208), PixelCanvas.Rgb(180, 204, 164), PixelCanvas.Rgb(216, 164, 130)
    };

    private static readonly Color[] RoofColors =
    {
        PixelCanvas.Rgb(176, 70, 56), PixelCanvas.Rgb(122, 82, 54), PixelCanvas.Rgb(82, 102, 134),
        PixelCanvas.Rgb(86, 122, 78), PixelCanvas.Rgb(200, 166, 78), PixelCanvas.Rgb(92, 92, 104)
    };

    /// <summary>Сколько всего вариантов окраски дома (стены × крыши × дымоход).</summary>
    public const int HouseStyleCount = 72;

    private static Sprite Cached(int key, System.Func<Sprite> create)
    {
        if (!Sprites.TryGetValue(key, out Sprite sprite) || sprite == null)
        {
            sprite = create();
            Sprites[key] = sprite;
        }
        return sprite;
    }

    public static UnityEngine.Tilemaps.Tile GetRoadTile(int mask)
    {
        if (!RoadTiles.TryGetValue(mask, out var tile) || tile == null)
        {
            tile = ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>();
            tile.sprite = Cached(1000 + mask, () => CreateRoadSprite(mask));
            tile.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.None;
            RoadTiles[mask] = tile;
        }
        return tile;
    }

    /// <summary>Убирает диагональные биты, которые ни на что не влияют (если не заняты обе соседние стороны).</summary>
    public static int NormalizeRoadMask(int mask)
    {
        if ((mask & N) == 0 || (mask & E) == 0) mask &= ~NE;
        if ((mask & S) == 0 || (mask & E) == 0) mask &= ~SE;
        if ((mask & S) == 0 || (mask & W) == 0) mask &= ~SW;
        if ((mask & N) == 0 || (mask & W) == 0) mask &= ~NW;
        return mask;
    }

    /// <summary>
    /// Тайл дороги по маске соседей: неровный край, скруглённые внешние углы и выемки во внутренних.
    /// </summary>
    private static Sprite CreateRoadSprite(int mask)
    {
        const int R = 4;
        var canvas = new PixelCanvas(Tile, Tile);

        bool n = (mask & N) != 0, e = (mask & E) != 0, s = (mask & S) != 0, w = (mask & W) != 0;
        bool ne = (mask & NE) != 0, se = (mask & SE) != 0, sw = (mask & SW) != 0, nw = (mask & NW) != 0;

        Color dirt = PixelCanvas.Rgb(158, 118, 76);
        Color dirtDark = PixelCanvas.Rgb(136, 98, 62);
        Color dirtLight = PixelCanvas.Rgb(178, 138, 92);
        Color rim = PixelCanvas.Rgb(104, 72, 46);

        for (int y = 0; y < Tile; y++)
        {
            for (int x = 0; x < Tile; x++)
            {
                float dN = Tile - 1 - y, dS = y, dE = Tile - 1 - x, dW = x;
                float depth = 99f;

                if (!n) depth = Mathf.Min(depth, dN);
                if (!s) depth = Mathf.Min(depth, dS);
                if (!e) depth = Mathf.Min(depth, dE);
                if (!w) depth = Mathf.Min(depth, dW);

                if (!n && !e && dN < R && dE < R) depth = Mathf.Min(depth, R - Mathf.Sqrt((R - dN) * (R - dN) + (R - dE) * (R - dE)));
                if (!n && !w && dN < R && dW < R) depth = Mathf.Min(depth, R - Mathf.Sqrt((R - dN) * (R - dN) + (R - dW) * (R - dW)));
                if (!s && !e && dS < R && dE < R) depth = Mathf.Min(depth, R - Mathf.Sqrt((R - dS) * (R - dS) + (R - dE) * (R - dE)));
                if (!s && !w && dS < R && dW < R) depth = Mathf.Min(depth, R - Mathf.Sqrt((R - dS) * (R - dS) + (R - dW) * (R - dW)));

                if (n && e && !ne) depth = Mathf.Min(depth, Mathf.Sqrt(dN * dN + dE * dE) - 1.5f);
                if (s && e && !se) depth = Mathf.Min(depth, Mathf.Sqrt(dS * dS + dE * dE) - 1.5f);
                if (s && w && !sw) depth = Mathf.Min(depth, Mathf.Sqrt(dS * dS + dW * dW) - 1.5f);
                if (n && w && !nw) depth = Mathf.Min(depth, Mathf.Sqrt(dN * dN + dW * dW) - 1.5f);

                float edge = 0.6f + PixelCanvas.Hash(x, y, mask + 13) * 1.4f;
                if (depth < edge) continue;

                if (depth < edge + 1.3f)
                {
                    canvas.Set(x, y, rim);
                    continue;
                }

                float noise = PixelCanvas.Hash(x, y, mask * 31 + 5);
                canvas.Set(x, y, noise < 0.09f ? dirtDark : noise > 0.93f ? dirtLight : dirt);
            }
        }
        return canvas.ToSprite(new Vector2(0.5f, 0.5f));
    }

    public const int FenceN = 1, FenceE = 2, FenceS = 4, FenceW = 8;

    /// <summary>Спрайт секции забора. Pivot снизу по центру, клетка = нижние 16 пикселей.</summary>
    public static Sprite GetFence(int mask, bool gatePost)
    {
        return Cached(2000 + mask + (gatePost ? 100 : 0), () => CreateFenceSprite(mask, gatePost));
    }

    private static Sprite CreateFenceSprite(int mask, bool gatePost)
    {
        var c = new PixelCanvas(Tile, 24);
        Color wood = PixelCanvas.Rgb(168, 118, 66);
        Color woodDark = PixelCanvas.Rgb(120, 78, 42);
        Color woodLight = PixelCanvas.Rgb(204, 154, 92);

        if ((mask & FenceE) != 0) { c.Fill(9, 5, 7, 2, wood); c.Fill(9, 9, 7, 2, wood); }
        if ((mask & FenceW) != 0) { c.Fill(0, 5, 7, 2, wood); c.Fill(0, 9, 7, 2, wood); }
        if ((mask & FenceN) != 0) c.Fill(7, 8, 2, 16, woodDark);
        if ((mask & FenceS) != 0) c.Fill(7, 0, 2, 8, woodDark);

        if (gatePost)
        {
            c.Fill(5, 1, 6, 20, woodDark);
            c.Fill(6, 1, 2, 20, wood);
            c.Fill(4, 20, 8, 3, woodLight);
            c.Fill(4, 20, 8, 1, wood);
        }
        else
        {
            c.Fill(6, 2, 4, 12, wood);
            c.Fill(6, 2, 1, 12, woodLight);
            c.Fill(9, 2, 1, 12, woodDark);
            c.Fill(6, 13, 4, 1, woodLight);
        }

        c.OutlineShape(Outline);
        return c.ToSprite(new Vector2(0.5f, 0f));
    }

    /// <summary>Спрайт дома: ширина × (высота + 1 клетка крыши). Pivot снизу по центру футпринта.</summary>
    public static Sprite GetHouse(int widthTiles, int heightTiles, int style, bool enterable)
    {
        int key = 3000 + (((widthTiles * 32 + heightTiles) * HouseStyleCount + style) * 2 + (enterable ? 1 : 0));
        return Cached(key, () => CreateHouseSprite(widthTiles, heightTiles, style, enterable));
    }

    /// <summary>
    /// Рисует дом: стены, дверь (или заколоченную дверь), окна, дымоход и крышу-трапецию с черепицей.
    /// </summary>
    private static Sprite CreateHouseSprite(int wTiles, int hTiles, int style, bool enterable)
    {
        int W = wTiles * Tile;
        int H = (hTiles + 1) * Tile;
        var c = new PixelCanvas(W, H);

        Color wall = WallColors[style % 6];
        Color roof = RoofColors[(style / 6) % 6];
        bool chimney = (style / 36) % 2 == 0;

        int wallH = Mathf.RoundToInt(H * 0.42f);
        int roofBottom = wallH - 2;
        int roofTop = H - 5;
        int roofH = roofTop - roofBottom + 1;

        c.Fill(2, 0, W - 4, wallH, wall);
        for (int x = 4; x < W - 2; x += 4)
            for (int y = 3; y < wallH; y++)
                c.Set(x, y, PixelCanvas.Shade(wall, 0.87f));

        for (int x = 2; x < W - 2; x++)
            for (int y = 0; y < 3; y++)
                c.Set(x, y, PixelCanvas.Shade(PixelCanvas.Rgb(126, 126, 132), 0.9f + PixelCanvas.Hash(x, y, style) * 0.2f));

        Color glass = PixelCanvas.Rgb(150, 196, 226);
        Color frame = PixelCanvas.Rgb(244, 236, 214);

        int doorW = wTiles >= 3 ? 12 : 10;
        int doorH = Mathf.Min(wallH - 4, 18);
        int doorX = (W - doorW) / 2;
        int windowY = Mathf.Max(6, wallH / 2 - 1);

        if (enterable)
        {
            c.Fill(doorX - 1, 3, doorW + 2, doorH + 1, frame);
            c.Fill(doorX, 3, doorW, doorH, PixelCanvas.Rgb(96, 60, 34));
            for (int x = doorX + 2; x < doorX + doorW; x += 3)
                for (int y = 3; y < 3 + doorH; y++)
                    c.Set(x, y, PixelCanvas.Rgb(76, 46, 26));
            c.Set(doorX + doorW - 3, 3 + doorH / 2, PixelCanvas.Rgb(240, 200, 90));
            c.Fill(doorX - 1, 0, doorW + 2, 2, PixelCanvas.Rgb(150, 64, 60));
            c.Fill(doorX + doorW + 3, wallH / 2 + 2, 3, 4, PixelCanvas.Rgb(255, 214, 110));
            c.Outline(doorX + doorW + 3, wallH / 2 + 2, 3, 4, Outline);
        }

        if (W >= 40)
        {
            if (enterable)
            {
                DrawWindow(c, Mathf.Max(4, doorX - 13), windowY, glass, frame);
                DrawWindow(c, doorX + doorW + 8, windowY, glass, frame);
            }
            else
            {
                DrawWindow(c, W / 4 - 4, windowY, glass, frame);
                DrawWindow(c, W - W / 4 - 4, windowY, glass, frame);
            }
        }
        else if (!enterable)
        {
            DrawWindow(c, (W - 8) / 2, windowY, glass, frame);
        }

        if (!enterable && W >= 48)
        {
            c.Fill(doorX, 3, doorW, doorH, PixelCanvas.Shade(wall, 0.7f));
            c.Fill(doorX, 3 + doorH / 3, doorW, 2, PixelCanvas.Rgb(120, 84, 52));
            c.Fill(doorX, 3 + doorH * 2 / 3, doorW, 2, PixelCanvas.Rgb(120, 84, 52));
        }

        if (chimney)
        {
            int cx = Mathf.RoundToInt(W * 0.68f);
            c.Fill(cx, roofBottom + roofH / 3, 6, H - (roofBottom + roofH / 3), PixelCanvas.Rgb(138, 118, 108));
            c.Fill(cx, H - 3, 6, 2, PixelCanvas.Rgb(98, 82, 76));
        }

        float maxInset = Mathf.Min(W * 0.28f, 14f);
        for (int y = roofBottom; y <= roofTop; y++)
        {
            int row = y - roofBottom;
            float t = roofH > 1 ? row / (float)(roofH - 1) : 0f;
            int inset = Mathf.RoundToInt(t * maxInset);

            for (int x = inset; x < W - inset; x++)
            {
                float shade = 1f;
                if (row < 2) shade = 0.68f;
                else if (row % 4 == 0) shade = 0.84f;
                else if ((x + (row / 4) * 5) % 8 == 0) shade = 0.92f;
                else shade = 0.96f + PixelCanvas.Hash(x, y, style) * 0.08f;
                c.Set(x, y, PixelCanvas.Shade(roof, shade));
            }
        }

        c.OutlineShape(Outline);
        return c.ToSprite(new Vector2(0.5f, 0f));
    }

    private static void DrawWindow(PixelCanvas c, int x, int y, Color glass, Color frame)
    {
        c.Fill(x, y, 8, 8, frame);
        c.Fill(x + 1, y + 1, 6, 6, glass);
        c.Fill(x + 3, y + 1, 2, 6, frame);
        c.Fill(x + 1, y + 3, 6, 2, frame);
        c.Set(x + 1, y + 6, PixelCanvas.Rgb(220, 240, 250));
    }

    public static Sprite GetWell()
    {
        return Cached(4000, CreateWellSprite);
    }

    private static Sprite CreateWellSprite()
    {
        var c = new PixelCanvas(32, 44);
        Color stone = PixelCanvas.Rgb(150, 150, 156);
        Color stoneDark = PixelCanvas.Rgb(110, 110, 118);
        Color water = PixelCanvas.Rgb(58, 112, 176);
        Color wood = PixelCanvas.Rgb(132, 92, 56);
        Color roof = RoofColors[0];

        c.Fill(3, 2, 26, 12, stone);
        for (int y = 2; y < 14; y += 4)
            for (int x = 3; x < 29; x++)
                c.Set(x, y, stoneDark);
        for (int y = 2; y < 14; y++)
            for (int x = 3 + ((y / 4) % 2) * 4; x < 29; x += 8)
                c.Set(x, y, stoneDark);

        c.Fill(3, 14, 26, 4, PixelCanvas.Rgb(176, 176, 182));
        c.Fill(7, 15, 18, 3, water);
        c.Fill(9, 16, 6, 1, PixelCanvas.Rgb(120, 170, 220));

        c.Fill(5, 18, 2, 16, wood);
        c.Fill(25, 18, 2, 16, wood);
        for (int y = 33; y < 42; y++)
        {
            int inset = y - 33;
            for (int x = 1 + inset; x < 31 - inset; x++)
                c.Set(x, y, PixelCanvas.Shade(roof, y % 3 == 0 ? 0.84f : 1f));
        }
        c.Fill(15, 22, 2, 11, PixelCanvas.Rgb(86, 60, 38));

        c.OutlineShape(Outline);
        return c.ToSprite(new Vector2(0.5f, 0f));
    }

    public static Sprite GetLamp()
    {
        return Cached(4001, () =>
        {
            var c = new PixelCanvas(16, 32);
            Color iron = PixelCanvas.Rgb(66, 58, 56);
            c.Fill(5, 0, 6, 3, iron);
            c.Fill(7, 3, 2, 19, iron);
            c.Fill(4, 29, 8, 2, iron);
            c.Fill(5, 22, 6, 7, PixelCanvas.Rgb(255, 220, 120));
            c.Fill(7, 24, 2, 3, PixelCanvas.Rgb(255, 246, 200));
            c.Outline(5, 22, 6, 7, iron);
            c.OutlineShape(Outline);
            return c.ToSprite(new Vector2(0.5f, 0f));
        });
    }

    public static Sprite GetCrate()
    {
        return Cached(4002, () =>
        {
            var c = new PixelCanvas(16, 16);
            Color wood = PixelCanvas.Rgb(176, 128, 72);
            Color dark = PixelCanvas.Rgb(122, 84, 46);
            c.Fill(2, 1, 12, 11, wood);
            c.Outline(2, 1, 12, 11, dark);
            for (int i = 0; i < 9; i++) { c.Set(3 + i, 2 + i, dark); c.Set(12 - i, 2 + i, dark); }
            c.OutlineShape(Outline);
            return c.ToSprite(new Vector2(0.5f, 0f));
        });
    }

    public static Sprite GetBarrel()
    {
        return Cached(4003, () =>
        {
            var c = new PixelCanvas(16, 16);
            Color wood = PixelCanvas.Rgb(158, 108, 62);
            Color band = PixelCanvas.Rgb(82, 78, 84);
            c.Fill(3, 1, 10, 12, wood);
            c.Fill(2, 3, 12, 8, wood);
            for (int x = 4; x < 13; x += 3)
                for (int y = 1; y < 13; y++)
                    c.Set(x, y, PixelCanvas.Shade(wood, 0.82f));
            c.Fill(2, 3, 12, 1, band);
            c.Fill(2, 9, 12, 1, band);
            c.OutlineShape(Outline);
            return c.ToSprite(new Vector2(0.5f, 0f));
        });
    }

    public static Sprite GetFlowers(int variant)
    {
        variant = Mathf.Abs(variant) % 4;
        return Cached(4010 + variant, () =>
        {
            var c = new PixelCanvas(16, 16);
            Color[] petals =
            {
                PixelCanvas.Rgb(236, 90, 110), PixelCanvas.Rgb(248, 220, 90),
                PixelCanvas.Rgb(240, 240, 250), PixelCanvas.Rgb(150, 120, 230)
            };
            Color stem = PixelCanvas.Rgb(58, 120, 56);
            for (int i = 0; i < 5; i++)
            {
                int x = 2 + Mathf.FloorToInt(PixelCanvas.Hash(i, 1, variant) * 11);
                int y = 2 + Mathf.FloorToInt(PixelCanvas.Hash(i, 2, variant) * 9);
                c.Set(x, y - 1, stem);
                c.Set(x, y - 2, stem);
                c.Set(x, y, petals[(variant + i) % petals.Length]);
                c.Set(x - 1, y, PixelCanvas.Shade(petals[(variant + i) % petals.Length], 0.9f));
                c.Set(x + 1, y, PixelCanvas.Shade(petals[(variant + i) % petals.Length], 0.9f));
                c.Set(x, y + 1, petals[(variant + i) % petals.Length]);
            }
            return c.ToSprite(new Vector2(0.5f, 0f));
        });
    }

    /// <summary>
    /// Комната внутри дома: стены, пол из досок, кровать, стол, окна. Pivot в левом нижнем углу.
    /// Мебель, через которую нельзя пройти, добавляется в obstacles (в клетках: x, y, ширина, высота).
    /// </summary>
    public static Sprite CreateRoom(int wTiles, int hTiles, int seed, List<Rect> obstacles)
    {
        int W = wTiles * Tile;
        int H = hTiles * Tile;
        var c = new PixelCanvas(W, H);

        Color wallWood = PixelCanvas.Rgb(116, 80, 52);
        Color wallLight = PixelCanvas.Rgb(150, 108, 70);
        Color floorBase = PixelCanvas.Rgb(190, 146, 98);

        c.Fill(0, 0, W, H, wallWood);

        int backY = (hTiles - 2) * Tile;
        c.Fill(Tile, backY, W - 2 * Tile, 2 * Tile, wallLight);
        for (int x = Tile; x < W - Tile; x += 6)
            c.Fill(x, backY, 1, 2 * Tile, PixelCanvas.Shade(wallLight, 0.84f));
        c.Fill(Tile, backY, W - 2 * Tile, 3, PixelCanvas.Rgb(86, 58, 38));

        Color glass = PixelCanvas.Rgb(150, 196, 226);
        Color frame = PixelCanvas.Rgb(244, 236, 214);
        foreach (int wx in new[] { W / 2 - 28, W / 2 + 12 })
        {
            c.Fill(wx - 1, backY + 12, 18, 16, frame);
            c.Fill(wx + 1, backY + 14, 14, 12, glass);
            c.Fill(wx + 7, backY + 14, 2, 12, frame);
            c.Fill(wx + 1, backY + 19, 14, 2, frame);
        }

        for (int y = Tile; y < backY; y++)
        {
            for (int x = Tile; x < W - Tile; x++)
            {
                int row = y / 4;
                float shade = 0.94f + PixelCanvas.Hash(row, (x + row * 11) / 24, seed) * 0.12f;
                bool seam = y % 4 == 0 || (x + row * 13) % 24 == 0;
                c.Set(x, y, PixelCanvas.Shade(floorBase, seam ? 0.78f : shade));
            }
        }

        int rugX = W / 2 - 32, rugY = Tile + 4;
        c.Fill(rugX, rugY, 64, 36, PixelCanvas.Rgb(150, 60, 60));
        c.Outline(rugX, rugY, 64, 36, PixelCanvas.Rgb(226, 190, 120));
        c.Outline(rugX + 4, rugY + 4, 56, 28, PixelCanvas.Rgb(226, 190, 120));

        int bedX = Tile, bedY = backY - 2 * Tile;
        c.Fill(bedX + 1, bedY, 30, 32, PixelCanvas.Rgb(120, 82, 48));
        c.Fill(bedX + 3, bedY + 3, 26, 28, PixelCanvas.Rgb(236, 230, 218));
        c.Fill(bedX + 3, bedY + 3, 26, 16, PixelCanvas.Rgb(84, 118, 170));
        c.Fill(bedX + 5, bedY + 22, 22, 7, PixelCanvas.Rgb(255, 250, 240));
        c.Outline(bedX + 1, bedY, 30, 32, Outline);
        obstacles?.Add(new Rect(1, hTiles - 4, 2, 2));

        int tableX = (wTiles / 2 - 1) * Tile, tableY = (hTiles / 2) * Tile;
        c.Fill(tableX, tableY, 3 * Tile, Tile + 4, PixelCanvas.Rgb(172, 122, 70));
        c.Fill(tableX, tableY, 3 * Tile, 3, PixelCanvas.Rgb(126, 86, 48));
        c.Outline(tableX, tableY, 3 * Tile, Tile + 4, Outline);
        c.Fill(tableX + 20, tableY + 12, 8, 6, PixelCanvas.Rgb(236, 230, 218));
        obstacles?.Add(new Rect(wTiles / 2 - 1, hTiles / 2, 3, 1));

        c.Fill((wTiles / 2 - 1) * Tile, 0, 2 * Tile, Tile, PixelCanvas.Rgb(96, 70, 44));
        c.Fill((wTiles / 2 - 1) * Tile + 2, 0, 2 * Tile - 4, 4, PixelCanvas.Rgb(150, 64, 60));

        c.Outline(0, 0, W, H, Outline);
        return c.ToSprite(new Vector2(0f, 0f));
    }
}
