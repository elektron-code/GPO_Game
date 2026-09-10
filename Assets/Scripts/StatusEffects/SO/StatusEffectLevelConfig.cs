using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StatusEffectLevelConfig", menuName = "Alchemy/Status Effect Level Config")]
public class StatusEffectLevelConfig : ScriptableObject
{
    public List<LevelThreshold> Thresholds;

    /// <summary>
    /// Определяет уровень по силе.
    /// </summary>
    public StatusEffectLevel GetLevel(float power)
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
    public StatusEffectLevel Level;
    public float MinPower; //Нижняя граница 
    public float MaxPower; // верхняя граница (включительно)
}