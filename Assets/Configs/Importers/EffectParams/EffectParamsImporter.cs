using UnityEngine;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// Импортирует параметры эффектов из CSV-файла в EffectParamsConfig.
/// </summary>
public class EffectParamsImporter
{
    private readonly string _folderPath;

    public EffectParamsImporter(string folderPath)
    {
        _folderPath = folderPath;
    }

    /// <summary>
    /// Загружает параметры из CSV-файла.
    /// </summary>
    public EffectParams Load()
    {
        EffectParams config = ScriptableObject.CreateInstance<EffectParams>();
        config.entries = new List<EffectParameter>();

        string[] lines = ReadCsv("EffectParams.csv");
        if (lines.Length == 0)
        {
            Debug.LogWarning("[EffectParamsImporter] No data loaded.");
            return config;
        }

        char delimiter = DetectDelimiter(lines);

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] cols = line.Split(delimiter);
            if (cols.Length < 4) continue;

            EffectParameter entry = new EffectParameter
            {
                EffectClassName = cols[0].Trim(),
                Level = ParseLevel(cols[1].Trim()),
                Power = ParseFloat(cols[2].Trim()),
                Duration = ParseFloat(cols[3].Trim())
            };

            config.entries.Add(entry);
        }

        Debug.Log($"[EffectParamsImporter] Loaded {config.entries.Count} effect parameter entries.");
        return config;
    }

    private string[] ReadCsv(string fileName)
    {
        string path = Path.Combine(_folderPath, fileName);
        if (!File.Exists(path))
        {
            Debug.LogWarning($"[EffectParamsImporter] File not found: {path}");
            return new string[0];
        }

        return File.ReadAllLines(path);
    }

    private char DetectDelimiter(string[] lines)
    {
        if (lines.Length == 0) return ';';

        string header = lines[0];
        if (header.Contains(';')) return ';';
        if (header.Contains(',')) return ',';
        if (header.Contains('\t')) return '\t';

        return ';';
    }

    private StatusEffectLevel ParseLevel(string value)
    {
        return value.ToLower() switch
        {
            "weak" => StatusEffectLevel.Weak,
            "normal" => StatusEffectLevel.Normal,
            "strong" => StatusEffectLevel.Strong,
            "perfect" => StatusEffectLevel.Perfect,
            _ => StatusEffectLevel.Normal
        };
    }

    private float ParseFloat(string value)
    {
        // Заменяем запятую на точку для корректного парсинга
        string normalized = value.Replace(',', '.');
        if (float.TryParse(normalized, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out float result))
        {
            return result;
        }
        return 0f;
    }
}