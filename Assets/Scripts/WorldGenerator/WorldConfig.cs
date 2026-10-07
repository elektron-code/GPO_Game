using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Конфигурация мира для процедурной генерации.
/// </summary>
[CreateAssetMenu(fileName = "WorldConfig", menuName = "World/WorldConfig")]
public class WorldConfig : ScriptableObject
{
    [Header("Basic Settings")]
    public string WorldName = "World";
    public int Size = 128;
    public int Seed = 0; // 0 = использовать автоматический

    [Header("Noise Settings")]
    public NoiseSettings HeightNoise = new NoiseSettings();
    public NoiseSettings MoistureNoise = new NoiseSettings(); 

    [Header("Island Mask")]
    public bool UseIslandMask = true;
    public float FalloffPower = 3f;
    public float RadiusMultiplier = 0.85f;

    [Header("Layers (Order determines drawing order)")]
    public List<LayerData> Layers = new List<LayerData>();
}

/// <summary>
/// Настройки шума Перлина.
/// </summary>
[System.Serializable]
public class NoiseSettings
{
    public float Scale = 0.05f;
    public int Octaves = 3;
    public float Persistence = 0.5f;
    public float Lacunarity = 2f;
    public Vector2 Offset;
}

/// <summary>
/// Данные одного слоя (биома).
/// </summary>
[System.Serializable]
public class LayerData
{
    [Header("Layer Settings")]
    public string LayerName = "New Layer";
    public RuleTile RuleTile;
    public int OrderInLayer = 0;

    [Header("Spawn Condition")]
    public float MinHeight = 0f;
    public float MaxHeight = 1f;
    public float MinMoisture = 0f;
    public float MaxMoisture = 1f;

    [Header("Map")]
    [Tooltip("Цвет слоя на карте мира")]
    public Color MapColor = Color.gray;
}