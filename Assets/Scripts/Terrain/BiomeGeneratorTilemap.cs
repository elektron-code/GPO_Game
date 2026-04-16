using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.IO;
using NavMeshPlus.Components;

using UnityEngine.AI;
using UnityEngine.UIElements;

/// <summary>
/// Класс для генерации биомов на Tilemap.
/// Поддерживает сохранение карты и объектов.
/// Генерация выполняется асинхронно через корутину с прогрессом.
/// </summary>
public class BiomeGeneratorTilemap : MonoBehaviour
{
    public Sprite rockSprite;
    public List<Sprite> treeSprites;
    public List<Sprite> berrySprites;
    public List<Sprite> grassSprites;
    public List<Sprite> mushroomSprites;
    public List<Sprite> jungleSprites;
    public List<Sprite> desertSprites;
    public List<Sprite> jungleGrassSprites;
    

    [Header("Tilemap")]
    public Tilemap terrainTilemap;
    public TileBase waterTile;
    public TileBase sandTile;
    public TileBase grassTile;
    public TileBase forestTile;
    public TileBase swampTile;
    public TileBase rockTile;
    public TileBase desertTile;
    public TileBase jungleTile;
    public TileBase testTitle;
    public TileBase safeZoneTitle;

    [Header("Текстура")]
    public SpriteRenderer spriteRenderer;

    [Header("Параметры генерации")]
    public int width = 100;
    public int height = 100;
    [HideInInspector] public float offsetX, offsetY;
    [HideInInspector] public float heightScale, temperatureScale, moistureScale;
    [HideInInspector] public int regionCount = 4;

    [HideInInspector] public float[,] heightMap;
    [HideInInspector] public float[,] temperatureMap;
    [HideInInspector] public float[,] moistureMap;
    [HideInInspector] public int[,] regionMap;

    [Header("NavMesh")]
    public NavMeshSurface surface;

    [Header("Map")]
    private MapGeneration mapGen;
    private TerrainGeneration terrainGen;
    private RiverGeneration riverGen;
    public ObjectGeneration ObjectGen;
    private MapGlobal mapGlobal;

    [Header("Player")]
    public Player player;


    // Start оставлен пустым — генерацию запускает SceneLoader (GenerateMapWithProgress)
    void Start(){ }

    /// <summary>
    /// Запускает полную генерацию мира с прогрессом.
    /// </summary>
    public IEnumerator GenerateMapWithProgress(System.Action<float> onProgress = null, System.Action onComplete = null)
    {
        int typeGame = PlayerPrefs.GetInt("typeGame", 1);
        PlayerPrefs.DeleteKey("typeGame");

        switch (typeGame)
        {
            case 0:
                InitializeParameters();
                yield return RunFullGenerationWithProgress(onProgress, generateObjects: true);
                SaveMap();
                SaveObjects();
                break;
            case 1:
                if (LoadMap())
                {
                    yield return RunFullGenerationWithProgress(onProgress, generateObjects: false);
                    LoadObjects();
                    break;
                }
                else
                {

                    InitializeParameters();
                    yield return RunFullGenerationWithProgress(onProgress, generateObjects: true);
                    SaveMap();
                    SaveObjects();
                    break;
                }
            case 2:

                //int randomRegion = Random.Range(1, 5);
                int randomRegion = 5;
                InitializeParameters();
                yield return RunFullGenerationWithProgress(onProgress, generateObjects: true, randomRegion);
                break;
        }
        surface.BuildNavMesh();

        onComplete?.Invoke();
    }

    void InitializeParameters()
    {
        offsetX = Random.Range(0f, 10000f);
        offsetY = Random.Range(0f, 10000f);
        heightScale = Random.Range(5f, 10f);
        temperatureScale = Random.Range(5f, 10f);
        moistureScale = Random.Range(5f, 10f);
    }

    IEnumerator RunFullGenerationWithProgress(System.Action<float> onProgress, bool generateObjects = true, int typeRegionIndex = -1)
    {
        float totalSteps = generateObjects ? 5f : 4f;
        int step = 0;

        mapGen = new MapGeneration(this);
        mapGen.GenerateMaps();
        ReportProgress(++step, totalSteps, onProgress);
        yield return null;


        terrainGen = new TerrainGeneration(this, mapGen);
        terrainGen.SetSafeZoneCenter(20,20);
        terrainGen.GetSafeZoneSpawnPoint();
        player.transform.position = terrainGen.GetSafeZoneSpawnPoint();
        terrainGen.GenerateTerrain(typeRegionIndex);
        terrainTilemap = terrainGen.getTerrainTilemap();
        heightMap = mapGen.heightMap;
        ReportProgress(++step, totalSteps, onProgress);
        yield return null;


        if (typeRegionIndex != 1)
        {
            riverGen = new RiverGeneration(this, waterTile);
            riverGen.GenerateRivers();
            ReportProgress(++step, totalSteps, onProgress);
            yield return null;
        }
        
        mapGlobal = new MapGlobal(this);
        mapGlobal.GenerateMap();
        ReportProgress(++step, totalSteps, onProgress);
        yield return null;

        if (generateObjects)
        {
            ObjectGen = new ObjectGeneration(this);
            ObjectGen.MapGeneration();
            ReportProgress(++step, totalSteps, onProgress);
            yield return null;
        }

    }

    void ReportProgress(int current, float total, System.Action<float> onProgress)
    {
        if (onProgress != null)
            onProgress(Mathf.Clamp01(current / total));
    }

    // === СОХРАНЕНИЕ И ЗАГРУЗКА КАРТЫ ===

    public void SaveMap(string fileName = "map_save.json")
    {
        var data = new MapSaveData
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
        File.WriteAllText(Path.Combine(Application.persistentDataPath, fileName), json);
        Debug.Log("Карта сохранена: " + Path.Combine(Application.persistentDataPath, fileName));
    }

    public bool LoadMap(string fileName = "map_save.json")
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);
        if (!File.Exists(path)) return false;

        string json = File.ReadAllText(path);
        var data = JsonUtility.FromJson<MapSaveData>(json);

        offsetX = data.offsetX;
        offsetY = data.offsetY;
        heightScale = data.heightScale;
        temperatureScale = data.temperatureScale;
        moistureScale = data.moistureScale;
        width = data.width;
        height = data.height;
        regionCount = data.regionCount;

        return true;
    }

    // === СОХРАНЕНИЕ И ЗАГРУЗКА ОБЪЕКТОВ ===

    public void SaveObjects(string fileName = "objects_save.json")
    {
        if (ObjectGen == null || ObjectGen.generatedObjects == null) return;

        var data = new ObjectSaveData { objects = ObjectGen.generatedObjects };
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(Path.Combine(Application.persistentDataPath, fileName), json);
        Debug.Log("Объекты сохранены: " + Path.Combine(Application.persistentDataPath, fileName));
    }

    public bool LoadObjects(string fileName = "objects_save.json")
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);
        if (!File.Exists(path)) return false;

        // Удаляем старые объекты
        GameObject[] existing = GameObject.FindGameObjectsWithTag("GeneratedObject");
        foreach (var obj in existing)
            Object.Destroy(obj);

        // Загружаем данные
        string json = File.ReadAllText(path);
        var data = JsonUtility.FromJson<ObjectSaveData>(json);

        // Воссоздаём объекты
        foreach (var saved in data.objects)
        {
            CreateGameObjectFromSaved(saved);
        }

        return true;
    }

    private GameObject CreateGameObjectFromSaved(SavedObject saved)
    {
        Sprite sprite = FindSpriteByName(saved.spriteName);
        if (sprite == null) return null;

        Vector3 position = new Vector3(saved.x, saved.y, -0.1f);

        GameObject newObject = new GameObject(saved.spriteName);
        newObject.layer = LayerMask.NameToLayer("Default");
        newObject.tag = "GeneratedObject";
        newObject.transform.position = position;

        SpriteRenderer sr = newObject.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = Color.white;

        // Rigidbody2D обязателен для триггеров
        Rigidbody2D rb = newObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
        rb.simulated = true;

        // Триггер для взаимодействия
        BoxCollider2D trigger = newObject.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;

        if (saved.isTree)
        {
            trigger.size = new Vector2(1.7f, 1.7f);
            trigger.offset = new Vector2(0f, -1f);
        }
        else
        {
            trigger.size = new Vector2(1f, 1f);
            trigger.offset = Vector2.zero;
        }

        // Физический коллайдер (если был)
        if (saved.hasCollider)
        {
            BoxCollider2D physical = newObject.AddComponent<BoxCollider2D>();
            physical.isTrigger = false;

            if (saved.isTree)
            {
                // Убедимся, что posTree доступен
                if (ObjectGen == null) ObjectGen = new ObjectGeneration(this);
                sr.sortingOrder = ObjectGen.posTree--;
                newObject.transform.position += Vector3.up * 1f;

                physical.size = new Vector2(1f, 1f);
                physical.offset = new Vector2(0f, -1f);

                // Добавляем компонент NavMeshModifier чтобы деревья были непроходимы
                var navModifier = newObject.AddComponent<NavMeshModifier>();
                navModifier.overrideArea = true;
                navModifier.area = 1;
            }
            else
            {
                physical.size = trigger.size;
                physical.offset = trigger.offset;
            }
        }

        // Восстанавливаем resourceId
        ResourceDataHolder holder = newObject.AddComponent<ResourceDataHolder>();
        holder.resourceId = saved.resourceId;

        return newObject;
    }

    private Sprite FindSpriteByName(string name)
    {
        foreach (var s in treeSprites) if (s != null && s.name == name) return s;
        foreach (var s in berrySprites) if (s != null && s.name == name) return s;
        foreach (var s in grassSprites) if (s != null && s.name == name) return s;
        foreach (var s in mushroomSprites) if (s != null && s.name == name) return s;
        if (rockSprite != null && rockSprite.name == name) return rockSprite;
        return null;
    }
}

[System.Serializable]
public class MapSaveData
{
    public float offsetX, offsetY;
    public float heightScale, temperatureScale, moistureScale;
    public int width, height, regionCount;
}

[System.Serializable]
public class ObjectSaveData
{
    public List<SavedObject> objects;
}

[System.Serializable]
public class SavedObject
{
    public string spriteName;
    public float x, y;
    public bool hasCollider;
    public bool isTree;
    public string resourceId;
}