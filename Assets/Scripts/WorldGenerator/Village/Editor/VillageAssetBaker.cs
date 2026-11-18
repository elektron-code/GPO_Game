using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Собирает из готовых PNG в Assets/Village/Sprites префабы домов, пресеты, набор спрайтов дорог и забора.
/// </summary>
public static class VillageAssetBaker
{
    private const string Root = "Assets/Village";
    private const float PixelsPerUnit = 16f;
    private static readonly Regex HouseName = new Regex(@"^House_(\d+)x(\d+)_(\d+)_(Door|Closed)$");

    public static void Build()
    {
        AssetDatabase.Refresh();
        EnsureFolder(Root + "/Prefabs");
        EnsureFolder(Root + "/Presets");

        ImportSprites("Houses", SpriteAlignment.BottomCenter);
        ImportSprites("Props", SpriteAlignment.BottomCenter);
        ImportSprites("Road", SpriteAlignment.Center);
        ImportSprites("Fence", SpriteAlignment.Center);

        foreach (string path in Directory.GetFiles(Root + "/Sprites/Houses", "*.png"))
        {
            string name = Path.GetFileNameWithoutExtension(path);
            Match match = HouseName.Match(name);
            if (!match.Success) continue;

            var size = new Vector2Int(int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value));
            BuildHouse(name, path.Replace('\\', '/'), size, match.Groups[4].Value == "Door");
        }

        BuildSignpost();
        BuildTileset();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[VillageAssetBaker] Готово: ассеты в {Root}");
    }

    /// <summary>
    /// Подставляет собранные дома, указатель и набор спрайтов в конфиг и выключает процедурную графику.
    /// </summary>
    public static void AssignTo(VillageConfig config)
    {
        var houses = new List<BuildingPreset>();
        BuildingPreset plaza = null;

        foreach (string guid in AssetDatabase.FindAssets("t:BuildingPreset", new[] { Root + "/Presets" }))
        {
            var preset = AssetDatabase.LoadAssetAtPath<BuildingPreset>(AssetDatabase.GUIDToAssetPath(guid));
            if (preset.Id == "Signpost") plaza = preset;
            else houses.Add(preset);
        }

        Undo.RecordObject(config, "Assign village assets");
        config.Buildings = houses.ToArray();
        config.Plaza = plaza;
        config.Tileset = AssetDatabase.LoadAssetAtPath<VillageTileset>(Root + "/VillageTileset.asset");
        config.UseProceduralArt = false;
        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssets();
    }

    private static void BuildHouse(string name, string spritePath, Vector2Int size, bool enterable)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);

        var colliderSize = new Vector2(size.x - 0.2f, size.y * 0.55f);
        var colliderOffset = new Vector2(0f, -size.y / 2f + size.y * 0.3f);
        GameObject prefab = SavePrefab(name, sprite, size, colliderSize, colliderOffset);

        BuildingPreset preset = LoadOrCreatePreset(name);
        preset.Id = name;
        preset.Visual = BuildingVisual.Prefab;
        preset.Prefab = prefab;
        preset.Size = size;
        preset.MinCount = 0;
        preset.MaxCount = enterable ? 2 : 4;
        preset.Weight = enterable ? 0.6f : 1f;
        preset.Zone = VillageZone.Anywhere;
        preset.Enterable = enterable;
        preset.EnterChance = 1f;
        EditorUtility.SetDirty(preset);
    }

    private static void BuildSignpost()
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Sprites/Props/Signpost.png");
        if (sprite == null) return;

        var size = Vector2Int.one;
        GameObject prefab = SavePrefab("Signpost", sprite, size, new Vector2(0.5f, 0.4f), new Vector2(0f, -0.5f + 0.25f));

        BuildingPreset preset = LoadOrCreatePreset("Signpost");
        preset.Id = "Signpost";
        preset.Visual = BuildingVisual.Prefab;
        preset.Prefab = prefab;
        preset.Size = size;
        preset.Zone = VillageZone.Center;
        EditorUtility.SetDirty(preset);
    }

    private static void BuildTileset()
    {
        string path = Root + "/VillageTileset.asset";
        var tileset = AssetDatabase.LoadAssetAtPath<VillageTileset>(path);
        if (tileset == null)
        {
            tileset = ScriptableObject.CreateInstance<VillageTileset>();
            AssetDatabase.CreateAsset(tileset, path);
        }

        tileset.RoadTopLeft = Load("Road/Road_TopLeft");
        tileset.RoadTop = Load("Road/Road_Top");
        tileset.RoadTopRight = Load("Road/Road_TopRight");
        tileset.RoadLeft = Load("Road/Road_Left");
        tileset.RoadCenter = Load("Road/Road_Center");
        tileset.RoadRight = Load("Road/Road_Right");
        tileset.RoadBottomLeft = Load("Road/Road_BottomLeft");
        tileset.RoadBottom = Load("Road/Road_Bottom");
        tileset.RoadBottomRight = Load("Road/Road_BottomRight");

        tileset.FenceHorizontal = Load("Fence/Fence_Horizontal");
        tileset.FenceVertical = Load("Fence/Fence_Vertical");
        tileset.FenceCornerTopLeft = Load("Fence/Fence_CornerTopLeft");
        tileset.FenceCornerTopRight = Load("Fence/Fence_CornerTopRight");
        tileset.FenceCornerBottomLeft = Load("Fence/Fence_CornerBottomLeft");
        tileset.FenceCornerBottomRight = Load("Fence/Fence_CornerBottomRight");
        tileset.FenceEndLeft = Load("Fence/Fence_EndLeft");
        tileset.FenceEndRight = Load("Fence/Fence_EndRight");
        tileset.FenceEndTop = Load("Fence/Fence_EndTop");
        tileset.FenceEndBottom = Load("Fence/Fence_EndBottom");
        tileset.FenceTee = Load("Fence/Fence_Tee");

        tileset.Props = new[] { Load("Props/Barrel"), Load("Props/WaterBarrel"), Load("Props/Sack") };
        EditorUtility.SetDirty(tileset);
    }

    private static Sprite Load(string relativePath)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Sprites/{relativePath}.png");
    }

    private static void ImportSprites(string folder, SpriteAlignment alignment)
    {
        string dir = $"{Root}/Sprites/{folder}";
        if (!Directory.Exists(dir)) return;

        foreach (string file in Directory.GetFiles(dir, "*.png"))
        {
            string path = file.Replace('\\', '/');
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)alignment;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }
    }

    /// <summary>
    /// Корень префаба стоит в центре футпринта (так его ставит генератор), спрайт сдвинут вниз до нижней границы.
    /// </summary>
    private static GameObject SavePrefab(string name, Sprite sprite, Vector2Int size, Vector2 colliderSize, Vector2 colliderOffset)
    {
        var root = new GameObject(name);

        var visual = new GameObject("Sprite");
        visual.transform.SetParent(root.transform, false);
        visual.transform.localPosition = new Vector3(0f, -size.y / 2f, 0f);

        var renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        if (SortingLayer.NameToID("PlacedObjects") != 0) renderer.sortingLayerName = "PlacedObjects";

        var collider = root.AddComponent<BoxCollider2D>();
        collider.size = colliderSize;
        collider.offset = colliderOffset;

        string path = $"{Root}/Prefabs/{name}.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static BuildingPreset LoadOrCreatePreset(string name)
    {
        string path = $"{Root}/Presets/{name}.asset";
        var preset = AssetDatabase.LoadAssetAtPath<BuildingPreset>(path);
        if (preset != null) return preset;

        preset = ScriptableObject.CreateInstance<BuildingPreset>();
        AssetDatabase.CreateAsset(preset, path);
        return preset;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
