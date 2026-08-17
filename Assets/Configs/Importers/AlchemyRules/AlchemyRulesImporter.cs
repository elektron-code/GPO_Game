using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class AlchemyRulesImporter
{
    private readonly string _folderPath;

    public AlchemyRulesImporter(string folderPath)
    {
        _folderPath = folderPath;
    }

    public AlchemyRules Load()
    {
        AlchemyRules rules = ScriptableObject.CreateInstance<AlchemyRules>();

        rules.PrimaryInteractions = LoadPrimaryInteractions();
        rules.ModificationRules = LoadModificationRules();
        rules.BaseEffects = LoadBaseEffects();
        rules.CompositeRules = LoadCompositeRules();

        Debug.Log($"[AlchemyRulesImporter] Loaded {rules.PrimaryInteractions.Count} primary interactions, " +
                  $"{rules.ModificationRules.Count} modifications, " +
                  $"{rules.BaseEffects.Count} base effects, " +
                  $"{rules.CompositeRules.Count} composite rules.");

        return rules;
    }

    private List<PrimaryInteraction> LoadPrimaryInteractions()
    {
        var list = new List<PrimaryInteraction>();
        var lines = ReadCsv("PrimaryInteractions.csv");
        if (lines.Length == 0) return list;

        char delimiter = DetectDelimiter(lines);

        for (int i = 1; i < lines.Length; i++)
        {
            var cols = lines[i].Split(delimiter);
            if (cols.Length < 3) continue;

            list.Add(new PrimaryInteraction
            {
                Attribute1 = ParseAttribute(cols[0].Trim()),
                Attribute2 = ParseAttribute(cols[1].Trim()),
                ResultEffectClassName = cols[2].Trim()
            });
        }

        return list;
    }

    private List<ModificationRule> LoadModificationRules()
    {
        var list = new List<ModificationRule>();
        var lines = ReadCsv("ModificationRules.csv");
        if (lines.Length == 0) return list;

        char delimiter = DetectDelimiter(lines);

        for (int i = 1; i < lines.Length; i++)
        {
            var cols = lines[i].Split(delimiter);
            if (cols.Length < 3) continue;

            list.Add(new ModificationRule
            {
                ModifiedEffectClassName = cols[0].Trim(),
                ModifierAttribute = ParseAttribute(cols[1].Trim()),
                ResultEffectClassName = cols[2].Trim()
            });
        }

        return list;
    }

    private List<BaseEffectDefinition> LoadBaseEffects()
    {
        var list = new List<BaseEffectDefinition>();
        var lines = ReadCsv("BaseEffects.csv");
        if (lines.Length == 0) return list;

        char delimiter = DetectDelimiter(lines);

        for (int i = 1; i < lines.Length; i++)
        {
            var cols = lines[i].Split(delimiter);
            if (cols.Length < 2) continue;

            list.Add(new BaseEffectDefinition
            {
                Attribute = ParseAttribute(cols[0].Trim()),
                ResultEffectClassName = cols[1].Trim()
            });
        }

        return list;
    }

    private List<CompositionRule> LoadCompositeRules()
    {
        var list = new List<CompositionRule>();
        var lines = ReadCsv("CompositeRules.csv");
        if (lines.Length == 0) return list;

        char delimiter = DetectDelimiter(lines);

        for (int i = 1; i < lines.Length; i++)
        {
            var cols = lines[i].Split(delimiter);
            if (cols.Length < 2) continue;

            list.Add(new CompositionRule
            {
                FirstEffect = cols[0].Trim(),
                SecondEffect = cols[1].Trim()
            });
        }

        return list;
    }

    private string[] ReadCsv(string fileName)
    {
        string path = Path.Combine(_folderPath, fileName);
        if (!File.Exists(path))
        {
            Debug.LogWarning($"[AlchemyRulesImporter] File not found: {path}");
            return new string[0];
        }

        return File.ReadAllLines(path);
    }

    /// <summary>
    /// Определяет разделитель по первой строке CSV.
    /// </summary>
    private char DetectDelimiter(string[] lines)
    {
        if (lines.Length == 0) return ',';

        string header = lines[0];
        if (header.Contains(';')) return ';';
        if (header.Contains(',')) return ',';
        if (header.Contains('\t')) return '\t';

        return ',';
    }

    private IngredientAttribute ParseAttribute(string value)
    {
        if (string.IsNullOrEmpty(value)) return IngredientAttribute.None;

        return value.ToLower() switch
        {
            "heal" => IngredientAttribute.Heal,
            "duration" => IngredientAttribute.Duration,
            "speed" => IngredientAttribute.Speed,
            "damage" => IngredientAttribute.Damage,
            "poison" => IngredientAttribute.Poison,
            "none" => IngredientAttribute.None,
            _ => IngredientAttribute.None
        };
    }
}