using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "EffectParams", menuName = "Alchemy/Effect Params")]
public class EffectParams : ScriptableObject
{
    public List<EffectParameter> entries;

    /// <summary>
    /// Возвращает параметры для эффекта по имени класса и уровню.
    /// </summary>
    public EffectParameter GetParams(string effectClassName, StatusEffectLevel level)
    {
        return entries.Find(e => e.EffectClassName == effectClassName && e.Level == level);
    }
}

[System.Serializable]
public class EffectParameter
{
    public string EffectClassName; // "HealEffect", "RegenerationEffect", ...
    public StatusEffectLevel Level;
    public float Power;        // Сила эффекта (например, 10 для лечения)
    public float Duration;     // Длительность в секундах (0 для мгновенных)
}