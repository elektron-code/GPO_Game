using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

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
    public TileBase testTitle;   // Тайл для джунглей
    [Header("Текстура")]
    public Texture2D mapTexture;
    public SpriteRenderer spriteRenderer;

    [Header("Параметры генерации")]
    public int width = 100;       // Ширина карты
    public int height = 100;      // Высота карты

    [HideInInspector] public float offsetX, offsetY; // Смещение для шума
    [HideInInspector] public float heightScale, temperatureScale, moistureScale; // Масштабы для высоты, температуры и влажности
    [HideInInspector] public int scaleBiom = 1; // Масштаб биомов
    [HideInInspector] public int regionCount = 4; // Количество регионов
    [HideInInspector] public float[,] heightMap;
    [HideInInspector] public float[,] temperatureMap;
    [HideInInspector] public float[,] moistureMap;
    [HideInInspector] public int[,] regionMap;

    private MapGeneration mapGen;
    private TerrainGeneration terrainGen;
    private RiverGeneration riverGen;
    private ObjectGeneration ObjectGen;
    private MapGlobal mapGlobal;

    void Start()
    {
        InitializeParameters();
        mapGen = new MapGeneration(this);
        mapGen.GenerateMaps();
        
        terrainGen = new TerrainGeneration(this, mapGen);
        terrainGen.GenerateTerrain();

        terrainTilemap = terrainGen.getTerrainTilemap();
        heightMap = mapGen.heightMap;

        riverGen = new RiverGeneration(this, waterTile); 
        riverGen.GenerateRivers();

        ObjectGen = new ObjectGeneration(this);
        ObjectGen.MapGeneration();

        mapGlobal = new MapGlobal(this);
        mapGlobal.GenerateMap();
    }

    /// <summary>
    /// Инициализирует параметры генерации.
    /// </summary>
    void InitializeParameters()
    {
        offsetX = Random.Range(0f, 10000f);
        offsetY = Random.Range(0f, 10000f);
        heightScale = Random.Range(5f, 10f);
        temperatureScale = Random.Range(5f, 10f);
        moistureScale = Random.Range(5f, 10f);
    }
}



