using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using NavMeshPlus.Components;


/// <summary>
/// Класс для генерации объектов на карте в зависимости от биомов.
/// Поддерживает сохранение сгенерированных объектов.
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
    private TileBase jungleTile;
    private TileBase desertTile;

    public List<Sprite> treeSprites = new List<Sprite>();
    public List<Sprite> berrySprites = new List<Sprite>();
    public List<Sprite> grassSprites = new List<Sprite>();
    public List<Sprite> mushroomSprites = new List<Sprite>();
    public List<Sprite> jungleSprites = new List<Sprite>();
    public List<Sprite> desertSprites = new List<Sprite>();
    public List<Sprite> jungleGrassSprites = new List<Sprite>();
    

    public List<SavedObject> generatedObjects = new List<SavedObject>(); // ← для сохранения
    public int posTree = 32767;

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
        this.jungleTile = biomeGenerator.jungleTile;
        this.desertTile = biomeGenerator.desertTile;

        this.rockSprite = biomeGenerator.rockSprite;
        this.treeSprites = biomeGenerator.treeSprites;
        this.berrySprites = biomeGenerator.berrySprites;
        this.grassSprites = biomeGenerator.grassSprites;
        this.mushroomSprites = biomeGenerator.mushroomSprites;
        this.jungleSprites = biomeGenerator.jungleSprites;
        this.jungleGrassSprites = biomeGenerator.jungleGrassSprites;
        this.desertSprites = biomeGenerator.desertSprites;

    }

    public void MapGeneration()
    {
        generatedObjects.Clear(); // на случай повторного вызова

        for (int j = 0; j < width; j++)
        {
            for (int i = height - 1; i >= 0; i--)
            {
                Vector3Int tilePosition = new Vector3Int(i, j, 0);
                TileBase currentTile = terrainTilemap.GetTile(tilePosition);

                if (currentTile != riverTile && currentTile != waterTile && currentTile != rockTile)
                {
                    if (Random.Range(0f, 100f) < 25)
                    {
                        Vector3 objectPosition = new Vector3(i + 1, j + 1, -0.1f);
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
                        else if (currentTile == jungleTile)
                        {
                            Jungle(objectPosition);
                        }
                        else if (currentTile == desertTile)
                        {
                            Desert(objectPosition);
                        }
                    }
                }
            }
        }
    }

    private void Forest(Vector3 objectPosition)
    {
        float r = Random.Range(0f, 100f);
        if (r < 40) GenerateObject(GetRandomSprite(treeSprites), objectPosition, true, "0001", true);
        else if (r < 60) GenerateObject(GetRandomSprite(berrySprites), objectPosition, false, "0007");
        else if (r < 80) GenerateObject(GetRandomSprite(grassSprites), objectPosition, false, "0008");
        else if (r < 95) GenerateObject(GetRandomSprite(mushroomSprites), objectPosition, false, "0009");
    }

    private void Swamp(Vector3 objectPosition)
    {
        float r = Random.Range(0f, 100f);
        if (r < 30) GenerateObject(GetRandomSprite(treeSprites), objectPosition, true, "0001", true);
        else if (r < 50) GenerateObject(GetRandomSprite(berrySprites), objectPosition, false, "0007");
        else if (r < 70) GenerateObject(GetRandomSprite(grassSprites), objectPosition, false, "0008");
        else if (r < 95) GenerateObject(GetRandomSprite(mushroomSprites), objectPosition, false, "0009");
    }

    private void Steppe(Vector3 objectPosition)
    {
        float r = Random.Range(0f, 100f);
        if (r < 10) GenerateObject(GetRandomSprite(treeSprites), objectPosition, true, "0001", true);
        else if (r < 30) GenerateObject(rockSprite, objectPosition, true, "0003");
        else if (r < 95) GenerateObject(GetRandomSprite(grassSprites), objectPosition, false, "0008");
    }

    private void Jungle(Vector3 objectPosition)
    {
        float r = Random.Range(0f, 100f);
        if (r < 70) GenerateObject(GetRandomSprite(jungleSprites), objectPosition, true, "0001");
        else if (r < 100) GenerateObject(GetRandomSprite(jungleGrassSprites), objectPosition, false, "0008");
    }

    private void Desert(Vector3 objectPosition)
    {
        float r = Random.Range(0f, 200f);
        if (r < 2) GenerateObject(rockSprite, objectPosition, true, "0003");
        else if (r < 10) GenerateObject(GetRandomSprite(desertSprites), objectPosition, false, "0008");
    }


    private void GenerateObject(Sprite sprite, Vector3 position, bool setCollider, string resourceId, bool itTree = false)
    {
        if (sprite == null) return;

        // Сохраняем данные
        generatedObjects.Add(new SavedObject
        {
            spriteName = sprite.name,
            x = position.x,
            y = position.y,
            hasCollider = setCollider,
            isTree = itTree,
            resourceId = resourceId
        });

        // Создаём объект
        GameObject newObject = new GameObject(sprite.name);
        newObject.layer = LayerMask.NameToLayer("Default");
        newObject.tag = "GeneratedObject";
        newObject.transform.position = position;

        SpriteRenderer sr = newObject.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = Color.white;

        // === Обязательный Rigidbody2D для работы триггеров ===
        Rigidbody2D rb = newObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static; 
        rb.simulated = true; 

        BoxCollider2D trigger = newObject.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;

        if (sprite != null)
        {
            
            if (itTree)
            {
                trigger.size = new Vector2(1.7f, 1.7f);
                trigger.offset = new Vector2(0, -1f);
            }
            else
            {
                trigger.size = new Vector2(1f, 1f);
                trigger.offset = Vector2.zero;
            }
        }

        //  физический коллайдер
        if (setCollider)
        {
            BoxCollider2D physical = newObject.AddComponent<BoxCollider2D>();
            physical.isTrigger = false;

            if (itTree)
            {
                sr.sortingOrder = posTree--;
                newObject.transform.position += Vector3.up * 1f;

                // Физический коллайдер
                physical.size = new Vector2(1f, 1f);
                physical.offset = new Vector2(0f, -1f);

                // Добавляем компонент NavMeshModifier чтобы деревья были непроходимы
                var navModifier = newObject.AddComponent<NavMeshModifier>();
                navModifier.overrideArea = true;
                navModifier.area = 1;

            }
            else
            {
                // Для камней и др. — делаем физ. коллайдер как триггер
                physical.size = trigger.size;
                physical.offset = trigger.offset;
            }
        }
        ResourceDataHolder holder = newObject.AddComponent<ResourceDataHolder>();
        holder.resourceId = resourceId;
        holder.hp = Random.Range(5, 100);
    }

    private Sprite GetRandomSprite(List<Sprite> sprites)
    {
        if (sprites == null || sprites.Count == 0) return null;
        return sprites[Random.Range(0, sprites.Count)];
    }
}