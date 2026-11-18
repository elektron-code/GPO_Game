using UnityEngine;

/// <summary>
/// Готовые спрайты деревни: дороги, забор и мелкий декор. Если задан в VillageConfig,
/// генератор берёт спрайты отсюда и ничего не рисует из кода.
/// </summary>
[CreateAssetMenu(fileName = "VillageTileset", menuName = "World/Village/Village Tileset")]
public class VillageTileset : ScriptableObject
{
    [Header("Дороги")]
    public Sprite RoadTopLeft;
    public Sprite RoadTop;
    public Sprite RoadTopRight;
    public Sprite RoadLeft;
    public Sprite RoadCenter;
    public Sprite RoadRight;
    public Sprite RoadBottomLeft;
    public Sprite RoadBottom;
    public Sprite RoadBottomRight;

    [Header("Забор")]
    public Sprite FenceHorizontal;
    public Sprite FenceVertical;
    public Sprite FenceCornerTopLeft;
    public Sprite FenceCornerTopRight;
    public Sprite FenceCornerBottomLeft;
    public Sprite FenceCornerBottomRight;
    public Sprite FenceEndLeft;
    public Sprite FenceEndRight;
    public Sprite FenceEndTop;
    public Sprite FenceEndBottom;
    public Sprite FenceTee;

    [Header("Декор")]
    [Tooltip("Бочки, мешки и т.п. Ставятся у стен домов")]
    public Sprite[] Props;

    public bool HasRoads => RoadCenter != null;
    public bool HasFence => FenceHorizontal != null;
    public bool HasProps => Props != null && Props.Length > 0;

    /// <summary>
    /// Спрайт дороги по наличию соседних клеток. Внутренние углы в наборе не предусмотрены, там берётся центр.
    /// </summary>
    public Sprite GetRoad(bool north, bool east, bool south, bool west)
    {
        if (!north && !west) return RoadTopLeft;
        if (!north && !east) return RoadTopRight;
        if (!south && !west) return RoadBottomLeft;
        if (!south && !east) return RoadBottomRight;
        if (!north) return RoadTop;
        if (!south) return RoadBottom;
        if (!west) return RoadLeft;
        if (!east) return RoadRight;
        return RoadCenter;
    }

    /// <summary>
    /// Секция забора по соседям (VillageArt.FenceN/E/S/W). Что не нашлось, заменяется прямой секцией.
    /// </summary>
    public Sprite GetFence(int mask)
    {
        Sprite sprite;
        switch (mask)
        {
            case VillageArt.FenceE | VillageArt.FenceW: sprite = FenceHorizontal; break;
            case VillageArt.FenceN | VillageArt.FenceS: sprite = FenceVertical; break;
            case VillageArt.FenceE | VillageArt.FenceS: sprite = FenceCornerTopLeft; break;
            case VillageArt.FenceS | VillageArt.FenceW: sprite = FenceCornerTopRight; break;
            case VillageArt.FenceN | VillageArt.FenceE: sprite = FenceCornerBottomLeft; break;
            case VillageArt.FenceN | VillageArt.FenceW: sprite = FenceCornerBottomRight; break;
            case VillageArt.FenceE: sprite = FenceEndLeft; break;
            case VillageArt.FenceW: sprite = FenceEndRight; break;
            case VillageArt.FenceN: sprite = FenceEndBottom; break;
            case VillageArt.FenceS: sprite = FenceEndTop; break;
            case VillageArt.FenceE | VillageArt.FenceS | VillageArt.FenceW: sprite = FenceTee; break;
            case VillageArt.FenceN | VillageArt.FenceS | VillageArt.FenceE:
            case VillageArt.FenceN | VillageArt.FenceS | VillageArt.FenceW:
                sprite = FenceVertical;
                break;
            default: sprite = FenceHorizontal; break;
        }
        return sprite != null ? sprite : FenceHorizontal;
    }
}
