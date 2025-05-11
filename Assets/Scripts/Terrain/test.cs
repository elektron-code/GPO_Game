#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Tilemaps;

public class test
{
    private Tilemap tilemap; // Ссылка на Tilemap
    private int mapWidth = 2048; // Ширина текстуры карты (увеличено до 2048)
    private int mapHeight = 2048; // Высота текстуры карты (увеличено до 2048)
    private Texture2D mapTexture; // Текстура карты
    private SpriteRenderer spriteRenderer; // Компонент SpriteRenderer для отображения спрайта

    public test(BiomeGeneratorTilemap biomeGenerator)
    {
        this.tilemap = biomeGenerator.terrainTilemap;
        this.mapWidth = biomeGenerator.width * 4; // Увеличиваем разрешение в 4 раза
        this.mapHeight = biomeGenerator.height * 4; // Увеличиваем разрешение в 4 раза

        // Получаем ссылку на компонент SpriteRenderer
        this.spriteRenderer = biomeGenerator.GetComponent<SpriteRenderer>();
        if (this.spriteRenderer == null)
        {
            Debug.LogError("Компонент SpriteRenderer не найден!");
        }
    }

    public void GenerateMap()
    {
        // Получаем границы Tilemap
        BoundsInt bounds = tilemap.cellBounds;

        // Создаём новую текстуру с увеличенным разрешением
        mapTexture = new Texture2D(mapWidth, mapHeight, TextureFormat.RGBA32, false);
        mapTexture.filterMode = FilterMode.Point; // Отключаем интерполяцию для четкости

        // Размер одного тайла в пикселях
        int tileSize = Mathf.Min(mapWidth / bounds.size.x, mapHeight / bounds.size.y);

        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                // Преобразуем координаты текстуры в координаты Tilemap
                int tileX = x / tileSize + bounds.xMin;
                int tileY = y / tileSize + bounds.yMin;

                // Получаем тайл по координатам
                TileBase tile = tilemap.GetTile(new Vector3Int(tileX, tileY, 0));
                // Определяем цвет пикселя
                Color pixelColor = GetTileColor(tile);

                mapTexture.SetPixel(x, y, pixelColor);
            }
        }

        // Применяем изменения к текстуре
        mapTexture.Apply();

        // Создаем спрайт из текстуры и сохраняем его в файл
        CreateSpriteFromTexture();
    }

    private Color GetTileColor(TileBase tile)
    {
        // Пример: назначьте цвета на основе названия тайла
        if (tile == null) return Color.black; // Пустой тайл
        if (tile.name.Contains("1 sand")) return new Color(1f, 0.92f, 0.6f); // Ярко-желтый
        if (tile.name.Contains("2 grass")) return new Color(0.2f, 0.8f, 0.2f); // Ярко-зеленый
        if (tile.name.Contains("3 forest")) return new Color(0f, 0.5f, 0f); // Темно-зеленый
        if (tile.name.Contains("4 swamp")) return new Color(0.5f, 0.5f, 0.5f); // Серый
        if (tile.name.Contains("5 rock")) return new Color(0.3f, 0.3f, 0.3f); // Темно-серый
        if (tile.name.Contains("8 testriver")) return new Color(0f, 0.5f, 1f); // Голубой
        if (tile.name.Contains("waterAnim")) return new Color(0f, 0.7f, 1f); // Светло-голубой
        return Color.white; // По умолчанию
    }

    private void CreateSpriteFromTexture()
    {
#if UNITY_EDITOR
        if (mapTexture == null)
        {
            Debug.LogError("Текстура не загружена!");
            return;
        }

        // Путь для сохранения файла
        string path = Application.dataPath + "/Resources/Sprites/Terrain/Map.png";

        // Проверяем, существует ли папка для сохранения
        string directory = System.IO.Path.GetDirectoryName(path);
        if (!System.IO.Directory.Exists(directory))
        {
            System.IO.Directory.CreateDirectory(directory);
        }

        // Преобразуем текстуру в байты
        byte[] bytes = mapTexture.EncodeToPNG();

        // Сохраняем файл
        System.IO.File.WriteAllBytes(path, bytes);

        Debug.Log("Спрайт успешно сохранен: " + path);

        // Обновляем базу данных ассетов Unity
        AssetDatabase.Refresh();

        // Создаем новый спрайт из текстуры
        Sprite newSprite = Sprite.Create(
            mapTexture,
            new Rect(0, 0, mapTexture.width, mapTexture.height),
            new Vector2(0.5f, 0.5f) // Позиция центра спрайта
        );

        // Назначаем новый спрайт компоненту SpriteRenderer
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = newSprite;
        }
#else
        Debug.LogError("Сохранение спрайтов в файл доступно только в Editor Mode.");
#endif
    }
}