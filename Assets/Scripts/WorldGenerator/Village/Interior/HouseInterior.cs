using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

/// <summary>
/// Интерьер дома. Комнаты строятся далеко за пределами карты мира (каждая в своей «ячейке»),
/// игрок переносится туда через PlayerTeleporter. Если у пресета нет InteriorPrefab, комната рисуется из кода.
/// </summary>
public class HouseInterior : MonoBehaviour
{
    private const float SlotStep = 60f;
    private const float SlotY = -120f;
    private const float SlotStartX = -120f;
    private static readonly Vector2Int MinRoomSize = new Vector2Int(8, 7);

    private static int _nextSlot;

    public Vector3 SpawnPoint { get; private set; }

    /// <summary>Сбрасывает счётчик комнат — вызывается при новой генерации мира.</summary>
    public static void ResetSlots() => _nextSlot = 0;

    /// <summary>
    /// Создаёт комнату в свободной ячейке за краем карты и возвращает её вместе с точкой появления игрока.
    /// </summary>
    public static HouseInterior Create(BuildingPreset preset, Transform parent, IObjectResolver container, Vector3 returnPosition, int seed)
    {
        Vector3 origin = new Vector3(SlotStartX - _nextSlot * SlotStep, SlotY, 0f);
        _nextSlot++;

        var root = new GameObject($"Interior_{preset.Id}");
        root.transform.SetParent(parent, false);
        root.transform.position = origin;
        var interior = root.AddComponent<HouseInterior>();

        Vector2Int size = Vector2Int.Max(preset.InteriorSize, MinRoomSize);

        if (preset.InteriorPrefab != null)
        {
            GameObject instance = container != null
                ? container.Instantiate(preset.InteriorPrefab, origin, Quaternion.identity, root.transform)
                : Instantiate(preset.InteriorPrefab, origin, Quaternion.identity, root.transform);

            var exit = instance.GetComponentInChildren<HouseExit>();
            if (exit == null) exit = CreateExit(root.transform, origin, size);
            exit.ReturnPosition = returnPosition;
            interior.SpawnPoint = exit.transform.position + Vector3.up * 1.3f;
            return interior;
        }

        BuildGeneratedRoom(root.transform, origin, size, seed);
        HouseExit generatedExit = CreateExit(root.transform, origin, size);
        generatedExit.ReturnPosition = returnPosition;
        interior.SpawnPoint = generatedExit.transform.position + Vector3.up * 1.3f;
        return interior;
    }

    /// <summary>
    /// Рисует комнату из кода и ставит коллайдеры стен и мебели.
    /// </summary>
    private static void BuildGeneratedRoom(Transform root, Vector3 origin, Vector2Int size, int seed)
    {
        var furniture = new List<Rect>();
        Sprite sprite = VillageArt.CreateRoom(size.x, size.y, seed, furniture);

        var visual = new GameObject("Room");
        visual.transform.SetParent(root, false);
        visual.transform.position = origin;
        var renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = -1000;

        var colliders = new GameObject("Colliders");
        colliders.transform.SetParent(root, false);
        colliders.transform.position = origin;

        int doorLeft = size.x / 2 - 1;
        int doorRight = size.x / 2 + 1;

        AddBox(colliders, new Rect(0, 0, 1, size.y));
        AddBox(colliders, new Rect(size.x - 1, 0, 1, size.y));
        AddBox(colliders, new Rect(0, size.y - 2, size.x, 2));
        AddBox(colliders, new Rect(0, 0, doorLeft, 1));
        AddBox(colliders, new Rect(doorRight, 0, size.x - doorRight, 1));
        AddBox(colliders, new Rect(doorLeft, -1, doorRight - doorLeft, 1));
        foreach (var rect in furniture) AddBox(colliders, rect);
    }

    private static void AddBox(GameObject target, Rect rect)
    {
        var box = target.AddComponent<BoxCollider2D>();
        box.size = rect.size;
        box.offset = rect.center;
    }

    private static HouseExit CreateExit(Transform root, Vector3 origin, Vector2Int size)
    {
        var door = new GameObject("Exit");
        door.transform.SetParent(root, false);
        door.transform.position = origin + new Vector3(size.x / 2f, 0.9f, 0f);

        int layer = LayerMask.NameToLayer("Interactable");
        if (layer >= 0) door.layer = layer;

        var trigger = door.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(2f, 1.4f);

        return door.AddComponent<HouseExit>();
    }
}
