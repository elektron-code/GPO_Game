using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Класс для генерации объектов на карте в зависимости от биомов.
/// </summary>
public class ObjectGeneration
{
    private Sprite rockSprite;
    private BiomeGeneratorTilemap biomeGenerator;
    private Tilemap terrainTilemap;
    private int width, height;

    private TileBase riverTile;
    private TileBase forestTile;
    private TileBase swampTile;
    private TileBase rockTile;
    private TileBase grassTile;
    private TileBase waterTile;

    /// <summary>
    /// Списки спрайтов для различных типов объектов.
    /// </summary>
    public List<Sprite> treeSprites = new List<Sprite>();
    public List<Sprite> berrySprites = new List<Sprite>();
    public List<Sprite> grassSprites = new List<Sprite>();
    public List<Sprite> mushroomSprites = new List<Sprite>();

    private int posTree = 32767;
    /// <summary>
    /// Конструктор класса.
    /// Инициализирует необходимые параметры из генератора биомов.
    /// </summary>
    /// <param name="biomeGenerator">Ссылка на генератор биомов.</param>
    public ObjectGeneration(BiomeGeneratorTilemap biomeGenerator)
    {
        
        this.terrainTilemap = biomeGenerator.terrainTilemap;
        this.width = biomeGenerator.width;
        this.height = biomeGenerator.height;
        this.riverTile = biomeGenerator.waterTile;
        this.forestTile = biomeGenerator.forestTile;
        this.swampTile = biomeGenerator.swampTile;
        this.rockTile = biomeGenerator.rockTile;
        this.grassTile = biomeGenerator.grassTile;
        this.waterTile = biomeGenerator.waterTile;
        // Инициализация списков спрайтов 
        this.rockSprite = biomeGenerator.rockSprite;
        this.treeSprites = biomeGenerator.treeSprites;
        this.berrySprites = biomeGenerator.berrySprites;
        this.grassSprites = biomeGenerator.grassSprites;
        this.mushroomSprites = biomeGenerator.mushroomSprites;
    }

    /// <summary>
    /// Основной метод для генерации объектов на карте.
    /// </summary>
    public void MapGeneration()
    {
        for (int j = 0; j < width; j++)
        {
            for (int i = height-1; i >= 0 ; i--) 
            {
                Vector3Int tilePosition = new Vector3Int(i, j);
                TileBase currentTile = terrainTilemap.GetTile(tilePosition);

                // Проверяем, что текущая позиция не является рекой или водой
                if (currentTile != riverTile && currentTile != waterTile && currentTile != rockTile)
                {
                    if (Random.Range(0f, 100f) < 25) // 25% шанс попытки создания объекта
                    {
                        Vector3 objectPosition = new Vector3(i+1 , j+1, -0.1f); // Центрируем объект

                        if (currentTile == forestTile)
                        {
                            Forest(objectPosition);
                        }
                        else if (currentTile == swampTile)
                        {
                            Swamp(objectPosition);
                        }
                        else if (currentTile == grassTile)
                        {
                            Steppe(objectPosition);
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Генерация объектов для биома "Лес".
    /// </summary>
    /// <param name="objectPosition">Позиция для размещения объекта.</param>
    private void Forest(Vector3 objectPosition)
    {
        float randomNum = Random.Range(0f, 100f);

        if (randomNum < 40) // 40% шанс появления дерева
        {
            GenerateObject(GetRandomSprite(treeSprites), objectPosition, true, true);
        }
        else if (randomNum < 60) // 20% шанс появления ягод
        {
            GenerateObject(GetRandomSprite(berrySprites), objectPosition, false);
        }
        else if (randomNum < 80) // 20% шанс появления травы
        {
            GenerateObject(GetRandomSprite(grassSprites), objectPosition, false);
        }
        else if (randomNum < 95) // 15% шанс появления грибов
        {
            GenerateObject(GetRandomSprite(mushroomSprites), objectPosition, false);
        }
        else
        {
            // 5% шанс, что ничего не появится
            //TODO
        }
    }

    /// <summary>
    /// Генерация объектов для биома "Болото".
    /// </summary>
    /// <param name="objectPosition">Позиция для размещения объекта.</param>
    private void Swamp(Vector3 objectPosition)
    {
        float randomNum = Random.Range(0f, 100f);

        if (randomNum < 30) // 30% шанс появления дерева
        {
            GenerateObject(GetRandomSprite(treeSprites), objectPosition, true, true);
        }
        else if (randomNum < 50) // 20% шанс появления ягод
        {
            GenerateObject(GetRandomSprite(berrySprites), objectPosition, false);
        }
        else if (randomNum < 70) // 20% шанс появления травы
        {
            GenerateObject(GetRandomSprite(grassSprites), objectPosition, false);
        }
        else if (randomNum < 95) // 25% шанс появления грибов
        {
            GenerateObject(GetRandomSprite(mushroomSprites), objectPosition, false);
        }
        else
        {
            // 5% шанс, что ничего не появится
            //TODO
        }
    }

    /// <summary>
    /// Генерация объектов для биома "Степь".
    /// </summary>
    /// <param name="objectPosition">Позиция для размещения объекта.</param>
    private void Steppe(Vector3 objectPosition)
    {
        float randomNum = Random.Range(0f, 100f);

        if (randomNum < 10) // 10% шанс появления дерева
        {
            GenerateObject(GetRandomSprite(treeSprites), objectPosition, true, true);
        }
        else if (randomNum < 30) // 20% шанс появления камней
        {
            GenerateObject(rockSprite, objectPosition, true); // Можно использовать префаб камня
        }
        else if (randomNum < 95) // 65% шанс появления травы
        {
            GenerateObject(GetRandomSprite(grassSprites), objectPosition, false);
        }
        else
        {
            // 5% шанс, что ничего не появится
            //TODO
        }
    }

    /// <summary>
    /// Создает объект на сцене.
    /// </summary>
    /// <param name="sprite">Спрайт объекта (если null, используется префаб).</param>
    /// <param name="position">Позиция объекта.</param>
    private void GenerateObject(Sprite sprite, Vector3 position, bool setCollider, bool itTree = false)
    {
        if (sprite == null)
        {
            return;
        }
        GameObject newObject = new GameObject(sprite.name);
        newObject.transform.position = position;
        SpriteRenderer spriteRenderer = newObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.color = Color.white;


        if (setCollider)
        {
            BoxCollider2D collider2D_obj = newObject.AddComponent<BoxCollider2D>();
            if (itTree) {
                spriteRenderer.sortingOrder = posTree--;
                newObject.transform.position = new Vector3(position.x , position.y+1, position.z);
                collider2D_obj.size = new Vector2(1,1);
                collider2D_obj.offset = new Vector2(0, -1);
            }
            
        }

    }

    /// <summary>
    /// Возвращает случайный спрайт из списка.
    /// </summary>
    /// <param name="sprites">Список спрайтов.</param>
    /// <returns>Случайный спрайт или null, если список пуст.</returns>
    private Sprite GetRandomSprite(List<Sprite> sprites)
    {
        if (sprites == null || sprites.Count == 0) return null;
        return sprites[Random.Range(0, sprites.Count)];
    }
}