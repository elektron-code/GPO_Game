using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.IO;

/// <summary>
/// Класс для генерации биомов на Tilemap.
/// Поддерживает следующие биомы: Океан/море, Берег, Болото, Лес, Горы, Степи, Пустыня, Джунгли.
/// </summary>
public class BiomeGeneratorTilemap : MonoBehaviour
{
    public Sprite rockSprite;
    public List<Sprite> treeSprites;
    public List<Sprite> berrySprites;
    public List<Sprite> grassSprites;
    public List<Sprite> mushroomSprites;

    [Header("Tilemap")]
    public Tilemap terrainTilemap; // Tilemap для размещения тайлов
    public TileBase waterTile;    // Тайл для воды (океан/море)
    public TileBase sandTile;     // Тайл для берега
    public TileBase grassTile;    // Тайл для травы (степь)
    public TileBase forestTile;   // Тайл для леса
    public TileBase swampTile;    // Тайл для болота
    public TileBase rockTile;     // Тайл для гор
    public TileBase desertTile;   // Тайл для пустыни
    public TileBase jungleTile;   // Тайл для джунглей
    public TileBase testTitle;    // Тайл для реки

    [Header("Текстура")]
    public SpriteRenderer spriteRenderer;

    [Header("Параметры генерации")]
    public int width = 100;       // Ширина карты
    public int height = 100;      // Высота карты
    [HideInInspector] public float offsetX, offsetY;
    [HideInInspector] public float heightScale, temperatureScale, moistureScale;
    [HideInInspector] public int regionCount = 4;

    [HideInInspector] public float[,] heightMap;
    [HideInInspector] public float[,] temperatureMap;
    [HideInInspector] public float[,] moistureMap;
    [HideInInspector] public int[,] regionMap;

    private MapGeneration mapGen;
    private TerrainGeneration terrainGen;
    private RiverGeneration riverGen;
    private ObjectGeneration objectGen;
    private MapGlobal mapGlobal;

    void Start()
    {
        bool isNewGame = PlayerPrefs.GetInt("IsNewGame", 1) == 1;

        if (isNewGame)
        {
            GenerateNewMap();
            SaveMap();
        }
        else
        {
            if (!LoadMap())
            {
                // Если сохранения нет — создаём новую карту
                GenerateNewMap();
                SaveMap();
            }
        }
    }

    /// <summary>
    /// Генерирует новую карту с новыми случайными параметрами.
    /// </summary>
    public void GenerateNewMap()
    {
        InitializeParameters();
        RunFullGeneration();
    }

    /// <summary>
    /// Загружает сохранённую карту из файла и генерирует её.
    /// </summary>
    /// <returns>true, если загрузка успешна</returns>
    public bool LoadMap(string fileName = "map_save.json")
    {
        string fullPath = Path.Combine(Application.persistentDataPath, fileName);
        if (!File.Exists(fullPath))
        {
            Debug.LogWarning("Сохранённая карта не найдена: " + fullPath);
            return false;
        }

        string json = File.ReadAllText(fullPath);
        MapSaveData data = JsonUtility.FromJson<MapSaveData>(json);

        // Восстанавливаем параметры
        offsetX = data.offsetX;
        offsetY = data.offsetY;
        heightScale = data.heightScale;
        temperatureScale = data.temperatureScale;
        moistureScale = data.moistureScale;
        width = data.width;
        height = data.height;
        regionCount = data.regionCount;

        RunFullGeneration(isNew: false);
        return true;
    }

    /// <summary>
    /// Сохраняет параметры текущей карты в файл.
    /// </summary>
    public void SaveMap(string fileName = "map_save.json")
    {
        MapSaveData data = new MapSaveData
        {
            offsetX = offsetX,
            offsetY = offsetY,
            heightScale = heightScale,
            temperatureScale = temperatureScale,
            moistureScale = moistureScale,
            width = width,
            height = height,
            regionCount = regionCount
        };

        string json = JsonUtility.ToJson(data, true);
        string fullPath = Path.Combine(Application.persistentDataPath, fileName);
        File.WriteAllText(fullPath, json);
        Debug.Log("Карта сохранена: " + fullPath);
    }

    /// <summary>
    /// Инициализирует случайные параметры генерации.
    /// Вызывается ТОЛЬКО при создании новой карты.
    /// </summary>
    void InitializeParameters()
    {
        offsetX = Random.Range(0f, 10000f);
        offsetY = Random.Range(0f, 10000f);
        heightScale = Random.Range(5f, 10f);
        temperatureScale = Random.Range(5f, 10f);
        moistureScale = Random.Range(5f, 10f);
    }

    /// <summary>
    /// Запускает полный процесс генерации карты.
    /// </summary>
    void RunFullGeneration(bool isNew = true)
    {
        if (isNew)
        {
            InitializeParameters();
        }

        mapGen = new MapGeneration(this);
        mapGen.GenerateMaps();

        terrainGen = new TerrainGeneration(this, mapGen);
        terrainGen.GenerateTerrain();
        terrainTilemap = terrainGen.getTerrainTilemap();
        heightMap = mapGen.heightMap;

        riverGen = new RiverGeneration(this, waterTile);
        riverGen.GenerateRivers();

        objectGen = new ObjectGeneration(this);
        objectGen.MapGeneration();

        mapGlobal = new MapGlobal(this);
        mapGlobal.GenerateMap();
    }
}

/// <summary>
/// Данные для сохранения параметров карты.
/// </summary>
[System.Serializable]
public class MapSaveData
{
    public float offsetX, offsetY;
    public float heightScale, temperatureScale, moistureScale;
    public int width, height, regionCount;
}