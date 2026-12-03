using System;
using UnityEngine;

public enum NpcRole
{
    Villager,
    Merchant,
    Guard,
    Elder,
    Innkeeper,
    Blacksmith
}

/// <summary>
/// Персонаж: имя, роль и черты характера, которые влияют на тон и темы разговора.
/// </summary>
[Serializable]
public class NpcProfile
{
    public string Name;
    public bool IsFemale;
    public NpcRole Role;
    public int Seed;

    [Range(0f, 1f)] public float Friendliness = 0.5f;
    [Range(0f, 1f)] public float Talkativeness = 0.5f;
    [Range(0f, 1f)] public float Curiosity = 0.5f;
    [Range(0f, 1f)] public float Greed = 0.5f;

    private static readonly string[] MaleStems = { "Бори", "Влади", "Яро", "Свято", "Радо", "Миро", "Добро", "Любо" };
    private static readonly string[] MaleEnds = { "слав", "мир", "лад", "мил", "бор" };
    private static readonly string[] FemaleStems = { "Бори", "Яро", "Свято", "Радо", "Миро", "Добро", "Любо" };
    private static readonly string[] FemaleEnds = { "слава", "мира", "мила" };
    private static readonly string[] ShortMaleNames = { "Ивар", "Горан", "Тимур", "Ждан", "Олег", "Игнат", "Лука", "Фома" };
    private static readonly string[] ShortFemaleNames = { "Мара", "Злата", "Ива", "Дана", "Весна", "Лада", "Рада", "Зоя" };

    private static readonly float[] RoleWeights = { 4f, 2f, 1.5f, 1f, 1.5f, 1f };

    /// <summary>
    /// Создаёт персонажа по сиду: один и тот же сид всегда даёт того же персонажа.
    /// Стражник и кузнец всегда мужчины, чтобы не усложнять согласование в репликах.
    /// </summary>
    public static NpcProfile Generate(int seed, NpcRole? forcedRole = null)
    {
        var random = new System.Random(seed);
        var profile = new NpcProfile { Seed = seed };

        profile.Role = forcedRole ?? PickRole(random);
        bool canBeFemale = profile.Role != NpcRole.Guard && profile.Role != NpcRole.Blacksmith;
        profile.IsFemale = canBeFemale && random.NextDouble() < 0.5;
        profile.Name = GenerateName(random, profile.IsFemale);

        profile.Friendliness = Trait(random);
        profile.Talkativeness = Trait(random);
        profile.Curiosity = Trait(random);
        profile.Greed = Trait(random);
        return profile;
    }

    /// <summary>
    /// Название должности с учётом рода.
    /// </summary>
    public string JobTitle
    {
        get
        {
            switch (Role)
            {
                case NpcRole.Merchant: return IsFemale ? "торговка" : "торговец";
                case NpcRole.Guard: return "стражник";
                case NpcRole.Elder: return "староста";
                case NpcRole.Innkeeper: return IsFemale ? "трактирщица" : "трактирщик";
                case NpcRole.Blacksmith: return "кузнец";
                default: return IsFemale ? "жительница" : "житель";
            }
        }
    }

    private static NpcRole PickRole(System.Random random)
    {
        float total = 0f;
        foreach (float weight in RoleWeights) total += weight;

        float roll = (float)random.NextDouble() * total;
        for (int i = 0; i < RoleWeights.Length; i++)
        {
            roll -= RoleWeights[i];
            if (roll <= 0f) return (NpcRole)i;
        }
        return NpcRole.Villager;
    }

    private static string GenerateName(System.Random random, bool female)
    {
        if (random.NextDouble() < 0.3)
        {
            string[] shortNames = female ? ShortFemaleNames : ShortMaleNames;
            return shortNames[random.Next(shortNames.Length)];
        }

        string[] stems = female ? FemaleStems : MaleStems;
        string[] ends = female ? FemaleEnds : MaleEnds;
        return stems[random.Next(stems.Length)] + ends[random.Next(ends.Length)];
    }

    private static float Trait(System.Random random)
    {
        return (float)(random.NextDouble() + random.NextDouble()) * 0.5f;
    }
}
