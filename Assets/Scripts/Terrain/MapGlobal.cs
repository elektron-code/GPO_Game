#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapGlobal
{
    // Ссылка на Tilemap — карта из тайлов (поля, воды и т.д.)
    private Tilemap tilemap;

    // Размеры финальной текстуры карты
    private int mapWidth = 2048;
    private int mapHeight = 2048;

    public TileBase waterTile;
    public TileBase sandTile;
    public TileBase grassTile;
    public TileBase forestTile;
    public TileBase swampTile;
    public TileBase rockTile;
    public TileBase desertTile;
    public TileBase jungleTile;
    public TileBase testTitle;
    // Текстура, которая будет содержать изображение всей карты
    private Texture2D mapTexture;

    // SpriteRenderer для отображения итоговой карты как спрайта
    private SpriteRenderer spriteRenderer;

    // Конструктор класса, принимает генератор биомов для получения данных
    public MapGlobal(BiomeGeneratorTilemap biomeGenerator)
    {
        this.tilemap = biomeGenerator.terrainTilemap; // Получаем ссылку на Tilemap
        this.mapWidth = biomeGenerator.width * 4;     // Увеличиваем ширину в 4 раза
        this.mapHeight = biomeGenerator.height * 4;   // Увеличиваем высоту в 4 раза

        this.testTitle = biomeGenerator.testTitle;
        this.forestTile = biomeGenerator.forestTile;
        this.swampTile = biomeGenerator.swampTile;
        this.rockTile = biomeGenerator.rockTile;
        this.grassTile = biomeGenerator.grassTile;
        this.waterTile = biomeGenerator.waterTile;
        this.jungleTile = biomeGenerator.jungleTile;
        this.desertTile = biomeGenerator.desertTile;
        this.sandTile = biomeGenerator.sandTile;

        // Получаем SpriteRenderer у объекта, чтобы потом отобразить карту
        this.spriteRenderer = biomeGenerator.spriteRenderer;
        if (this.spriteRenderer == null)
        {
            Debug.LogError("У объекта отсутствует SpriteRenderer!");
        }
    }

    // Основной метод для генерации текстуры карты
    public void GenerateMap()
    {
        // Получаем границы Tilemap
        BoundsInt bounds = tilemap.cellBounds;

        // Создаём новую текстуру нужного размера
        mapTexture = new Texture2D(mapWidth, mapHeight, TextureFormat.RGBA32, false);
        mapTexture.filterMode = FilterMode.Point; // Резкие края, без сглаживания

        // Вычисляем размер одного тайла в пикселях на текстуре
        int tileSize = Mathf.Min(mapWidth / bounds.size.x, mapHeight / bounds.size.y);

        // Проходим по всем пикселям текстуры
        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                // Определяем, какой тайл соответствует текущему пикселю
                int tileX = x / tileSize + bounds.xMin;
                int tileY = y / tileSize + bounds.yMin;

                // Получаем тайл по координатам
                TileBase tile = tilemap.GetTile(new Vector3Int(tileX, tileY, 0));

                // Получаем цвет этого тайла и устанавливаем его пикселю текстуры
                Color pixelColor = GetTileColor(tile);
                mapTexture.SetPixel(x, y, pixelColor);
            }
        }

        // Применяем изменения к текстуре
        mapTexture.Apply();

        // Создаём спрайт из полученной текстуры и показываем его
        CreateSpriteFromTexture();
    }


    // Метод возвращает цвет, соответствующий типу тайла
    private Color GetTileColor(TileBase tile)
    {
        if (tile == null) return Color.black; // Пустые места — черные
        if (tile == sandTile) return new Color(1f, 0.92f, 0.6f); // Песок
        if (tile == desertTile) return new Color(1f, 0.92f, 0.6f); // Пустыня
        if (tile == grassTile) return new Color(0.2f, 0.8f, 0.2f); // Трава
        if (tile == forestTile) return new Color(0f, 0.5f, 0f); // Лес
        if (tile == jungleTile) return new Color(0f, 0.5f, 0f); // Джунгли
        if (tile == swampTile) return new Color(0.5f, 0.5f, 0.5f); // Болото
        if (tile == rockTile) return new Color(0.3f, 0.3f, 0.3f); // Горы
        if (tile == testTitle) return new Color(0f, 0.7f, 1f); // Река
        if (tile == waterTile) return new Color(0f, 0.7f, 1f); // Вода
        return Color.white; // Все остальные типы — белый
    }

    // Метод создаёт спрайт из текстуры и применяет его к SpriteRenderer
    private void CreateSpriteFromTexture()
    {
#if UNITY_EDITOR
        if (mapTexture == null)
        {
            Debug.LogError("Текстура карты не была создана!");
            return;
        }

        // Путь, куда сохранится текстура карты
        string path = Application.dataPath + "/Resources/Sprites/Terrain/Map.png";

        // Создаём папки, если их нет
        string directory = System.IO.Path.GetDirectoryName(path);
        if (!System.IO.Directory.Exists(directory))
        {
            System.IO.Directory.CreateDirectory(directory);
        }

        // Кодируем текстуру в PNG-формат
        byte[] bytes = mapTexture.EncodeToPNG();

        // Сохраняем изображение на диск
        System.IO.File.WriteAllBytes(path, bytes);

        // Обновляем базу активов Unity, чтобы она увидела новый файл
        AssetDatabase.Refresh();

        // Создаём спрайт из текстуры
        Sprite newSprite = Sprite.Create(
            mapTexture,
            new Rect(0, 0, mapTexture.width, mapTexture.height),
            new Vector2(0.5f, 0.5f) // Центр привязки спрайта
        );

#else
        Debug.LogError("Сохранение карты доступно только в режиме редактора.");
#endif
    }
}