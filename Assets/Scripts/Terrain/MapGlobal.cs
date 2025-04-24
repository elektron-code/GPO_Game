#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapGlobal
{
    private Tilemap tilemap; // ������ �� Tilemap
    private int mapWidth = 2048; // ������ �������� ����� (��������� �� 2048)
    private int mapHeight = 2048; // ������ �������� ����� (��������� �� 2048)
    private Texture2D mapTexture; // �������� �����
    private SpriteRenderer spriteRenderer; // ��������� SpriteRenderer ��� ����������� �������

    public MapGlobal(BiomeGeneratorTilemap biomeGenerator)
    {
        this.tilemap = biomeGenerator.terrainTilemap;
        this.mapWidth = biomeGenerator.width * 4; // ����������� ���������� � 4 ����
        this.mapHeight = biomeGenerator.height * 4; // ����������� ���������� � 4 ����

        // �������� ������ �� ��������� SpriteRenderer
        this.spriteRenderer = biomeGenerator.GetComponent<SpriteRenderer>();
        if (this.spriteRenderer == null)
        {
            Debug.LogError("��������� SpriteRenderer �� ������!");
        }
    }

    public void GenerateMap()
    {
        // �������� ������� Tilemap
        BoundsInt bounds = tilemap.cellBounds;

        // ������ ����� �������� � ����������� �����������
        mapTexture = new Texture2D(mapWidth, mapHeight, TextureFormat.RGBA32, false);
        mapTexture.filterMode = FilterMode.Point; // ��������� ������������ ��� ��������

        // ������ ������ ����� � ��������
        int tileSize = Mathf.Min(mapWidth / bounds.size.x, mapHeight / bounds.size.y);

        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                // ����������� ���������� �������� � ���������� Tilemap
                int tileX = x / tileSize + bounds.xMin;
                int tileY = y / tileSize + bounds.yMin;

                // �������� ���� �� �����������
                TileBase tile = tilemap.GetTile(new Vector3Int(tileX, tileY, 0));
                // ���������� ���� �������
                Color pixelColor = GetTileColor(tile);

                mapTexture.SetPixel(x, y, pixelColor);
            }
        }

        // ��������� ��������� � ��������
        mapTexture.Apply();

        // ������� ������ �� �������� � ��������� ��� � ����
        CreateSpriteFromTexture();
    }

    private Color GetTileColor(TileBase tile)
    {
        // ������: ��������� ����� �� ������ �������� �����
        if (tile == null) return Color.black; // ������ ����
        if (tile.name.Contains("1 sand")) return new Color(1f, 0.92f, 0.6f); // ����-������
        if (tile.name.Contains("2 grass")) return new Color(0.2f, 0.8f, 0.2f); // ����-�������
        if (tile.name.Contains("3 forest")) return new Color(0f, 0.5f, 0f); // �����-�������
        if (tile.name.Contains("4 swamp")) return new Color(0.5f, 0.5f, 0.5f); // �����
        if (tile.name.Contains("5 rock")) return new Color(0.3f, 0.3f, 0.3f); // �����-�����
        if (tile.name.Contains("8 testriver")) return new Color(0f, 0.5f, 1f); // �������
        if (tile.name.Contains("waterAnim")) return new Color(0f, 0.7f, 1f); // ������-�������
        return Color.white; // �� ���������
    }

    private void CreateSpriteFromTexture()
    {
#if UNITY_EDITOR
        if (mapTexture == null)
        {
            Debug.LogError("�������� �� ���������!");
            return;
        }

        // ���� ��� ���������� �����
        string path = Application.dataPath + "/Resources/Sprites/Terrain/Map.png";

        // ���������, ���������� �� ����� ��� ����������
        string directory = System.IO.Path.GetDirectoryName(path);
        if (!System.IO.Directory.Exists(directory))
        {
            System.IO.Directory.CreateDirectory(directory);
        }

        // ����������� �������� � �����
        byte[] bytes = mapTexture.EncodeToPNG();

        // ��������� ����
        System.IO.File.WriteAllBytes(path, bytes);

        Debug.Log("������ ������� ��������: " + path);

        // ��������� ���� ������ ������� Unity
        AssetDatabase.Refresh();

        // ������� ����� ������ �� ��������
        Sprite newSprite = Sprite.Create(
            mapTexture,
            new Rect(0, 0, mapTexture.width, mapTexture.height),
            new Vector2(0.5f, 0.5f) // ������� ������ �������
        );

        // ��������� ����� ������ ���������� SpriteRenderer
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = newSprite;
        }
#else
        Debug.LogError("���������� �������� � ���� �������� ������ � Editor Mode.");
#endif
    }
}