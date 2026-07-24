using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Конфигурация мира для процедурной генерации.
/// </summary>
[CreateAssetMenu(fileName = "WorldConfig", menuName = "World/WorldConfig")]
public class WorldConfig : ScriptableObject
{
    [Header("Basic Settings")]
    public string worldName = "World";
    public int size = 128;
    public int seed = 0; // 0 = использовать автоматический

    [Header("Noise Settings")]
    public NoiseSettings heightNoise = new NoiseSettings();
    public NoiseSettings moistureNoise = new NoiseSettings();

    [Header("Island Mask")]
    public bool useIslandMask = true;
    public float falloffPower = 3f;
    public float radiusMultiplier = 0.85f;

    [Header("Layers (Order determines drawing order)")]
    public List<LayerData> layers = new List<LayerData>();
}

/// <summary>
/// Настройки шума Перлина.
/// </summary>
[System.Serializable]
public class NoiseSettings
{
    public float scale = 0.05f;
    public int octaves = 3;
    public float persistence = 0.5f;
    public float lacunarity = 2f;
    public Vector2 offset;
}

/// <summary>
/// Данные одного слоя (биома).
/// </summary>
[System.Serializable]
public class LayerData
{
    [Header("Layer Settings")]
    public string layerName = "New Layer";
    public RuleTile ruleTile;
    public int orderInLayer = 0;

    [Header("Spawn Condition")]
    public float minHeight = 0f;
    public float maxHeight = 1f;
    public float minMoisture = 0f;
    public float maxMoisture = 1f;

    [Header("Visual")]
    public bool useRandomSprites = false;
    public Sprite[] randomSprites;
}