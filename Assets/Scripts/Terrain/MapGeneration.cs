using UnityEngine;

public class MapGeneration
{
    private BiomeGeneratorTilemap biomeGenerator;
    private int width, height;
    private float heightScale, temperatureScale, moistureScale;
    private int regionCount;
    private float offsetX, offsetY;

    public float[,] heightMap { get; private set; }
    public float[,] temperatureMap { get; private set; }
    public float[,] moistureMap { get; private set; }
    public int[,] regionMap { get; private set; }

    public MapGeneration(BiomeGeneratorTilemap biomeGenerator)
    {
        this.biomeGenerator = biomeGenerator;
        this.width = biomeGenerator.width;
        this.height = biomeGenerator.height;
        this.regionCount = biomeGenerator.regionCount;
        this.offsetX = biomeGenerator.offsetX;
        this.offsetY = biomeGenerator.offsetY;
        this.heightScale = biomeGenerator.heightScale;
        this.temperatureScale = biomeGenerator.temperatureScale;
        this.moistureScale = biomeGenerator.moistureScale;
    }

    /// <summary>
    /// Инициализирует параметры генерации.
    /// </summary>


    /// <summary>
    /// Генерирует карты высоты, температуры, влажности и регионов.
    /// </summary>
    public void GenerateMaps()
    {
        heightMap = new float[width, height];
        temperatureMap = new float[width, height];
        moistureMap = new float[width, height];
        regionMap = new int[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GenerateHeight(x, y);
                GenerateTemperature(x, y);
                GenerateMoisture(x, y);
                GenerateRegion(x, y);
            }
        }
    }

    /// <summary>
    /// Генерирует значение высоты для заданных координат.
    /// </summary>
    void GenerateHeight(int x, int y)
    {
        float xCoord = (float)x / width * heightScale + offsetX;
        float yCoord = (float)y / height * heightScale + offsetY;
        heightMap[x, y] = Mathf.PerlinNoise(xCoord, yCoord);
    }

    /// <summary>
    /// Генерирует значение температуры для заданных координат.
    /// </summary>
    void GenerateTemperature(int x, int y)
    {
        float xCoord = (float)x / width * temperatureScale + offsetX + 5000;
        float yCoord = (float)y / height * temperatureScale + offsetY + 5000;
        temperatureMap[x, y] = Mathf.PerlinNoise(xCoord, yCoord);
    }

    /// <summary>
    /// Генерирует значение влажности для заданных координат.
    /// </summary>
    void GenerateMoisture(int x, int y)
    {
        float xCoord = (float)x / width * moistureScale + offsetX + 10000;
        float yCoord = (float)y / height * moistureScale + offsetY + 10000;
        moistureMap[x, y] = Mathf.PerlinNoise(xCoord, yCoord);
    }

    /// <summary>
    /// Генерирует индекс региона для заданных координат.
    /// </summary>
    void GenerateRegion(int x, int y)
    {
        float xCoord = (float)x / width * regionCount + offsetX;
        float yCoord = (float)y / height * regionCount + offsetY;
        float noiseValue = Mathf.PerlinNoise(xCoord, yCoord);
        regionMap[x, y] = Mathf.FloorToInt(noiseValue * regionCount);
    }
}