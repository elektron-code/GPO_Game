using UnityEngine;

/// <summary>
/// Данные сопротивления к одному типу урона.
/// </summary>
[System.Serializable]
public class ResistanceData
{
    public string Name; // для удобного отображения в инспекторе.

    [Tooltip("Тип урона")]
    public DamageType DamageType;

    [Tooltip("Базовое сопротивление (0 = нет, 1 = полная иммунность)")]
    [Range(-1f, 0.8f)]
    public float BaseResistance = 0f;

    [Tooltip("Есть ли иммунитет к этому типу урона (игнорирует сопротивление)")]
    public bool IsImmune = false;
}