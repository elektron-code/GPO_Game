using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PotionLevelConfig", menuName = "Alchemy/Potion Level Config")]
public class PotionLevelConfig : ScriptableObject
{
    public List<LevelThreshold> Thresholds;

    /// <summary>
    /// Определяет уровень по силе.
    /// </summary>
    public PotionLevel GetLevel(float power)
    {
        foreach (var threshold in Thresholds)
        {
            if (power <= threshold.MaxPower && power > threshold.MinPower)
                return threshold.Level;
        }

        // Если сила превышает все пороги — возвращаем последний уровень
        return Thresholds[Thresholds.Count - 1].Level;
    }
}

[System.Serializable]
public class LevelThreshold
{
    public PotionLevel Level;
    public float MinPower; //Нижняя граница 
    public float MaxPower; // верхняя граница (включительно)
}