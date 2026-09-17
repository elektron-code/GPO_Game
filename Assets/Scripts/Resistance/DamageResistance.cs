using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Компонент сопротивлений к типам урона.
/// </summary>
public class DamageResistance : MonoBehaviour, IDamageResistant
{
    private const float MIN_RESISTANCE = -1f;   // -100% (урон увеличивается)
    private const float MAX_RESISTANCE = 0.8f;  // 80% (максимальное сопротивление)
    private const float IMMUNE_RESISTANCE = 1f;

    private float _updateRate = 0.1f;
    private float _updateTimer = 0f;

    [Header("Resistances")]
    [SerializeField] private List<ResistanceData> _resistanceData = new List<ResistanceData>();

    // ===== Рантайм данные =====
    private Dictionary<DamageType, float> _baseResistances = new Dictionary<DamageType, float>();
    private Dictionary<DamageType, bool> _immunities = new Dictionary<DamageType, bool>();
    private List<ResistanceModifier> _activeModifiers = new List<ResistanceModifier>();

    public event System.Action<DamageType, float> OnResistanceChanged;

    private void Awake()
    {
        InitializeResistances();
    }

    private void Update()
    {
        _updateTimer += Time.deltaTime;
        if (_updateTimer >= _updateRate)
        {
            _updateTimer = 0f;
            UpdateModifiers();
        }
    }

    private void InitializeResistances()
    {
        _baseResistances.Clear();
        _immunities.Clear();

        foreach (var data in _resistanceData)
        {
            _baseResistances[data.DamageType] = data.BaseResistance;
            _immunities[data.DamageType] = data.IsImmune;
        }
    }

    private void UpdateModifiers()
    {
        for (int i = _activeModifiers.Count - 1; i >= 0; i--)
        {
            var modifier = _activeModifiers[i];
            modifier.Update(_updateRate);

            if (modifier.IsExpired)
            {
                _activeModifiers.RemoveAt(i);
                OnResistanceChanged?.Invoke(modifier.Type, GetResistance(modifier.Type));
            }
        }
    }

    public float GetResistance(DamageType type)
    {
        // Базовое сопротивление
        if (!_baseResistances.TryGetValue(type, out float baseResistance))
            return 0f;

        if (IsImmune(type)) return IMMUNE_RESISTANCE;

        // Суммируем все модификаторы
        float totalModifier = 0f;
        foreach (var mod in _activeModifiers)
        {
            if (mod.Type == type && !mod.IsExpired)
            {
                totalModifier += mod.Value;
            }
        }

        // Финальное значение с ограничением
        float final = Mathf.Clamp(baseResistance + totalModifier, MIN_RESISTANCE, MAX_RESISTANCE);

        return final;
    }

    public bool IsImmune(DamageType type)
    {
        return _immunities.TryGetValue(type, out bool immune) && immune;
    }

    public void AddResistanceModifier(DamageType type, float value, float duration, string sourceId)
    {
        if (string.IsNullOrEmpty(sourceId)) return;
        if (duration <= 0f) return;

        RemoveResistanceModifier(sourceId);

        var modifier = new ResistanceModifier(sourceId, type, value, duration);
        _activeModifiers.Add(modifier);

        OnResistanceChanged?.Invoke(type, GetResistance(type));
    }

    public void AddPermanentResistanceModifier(DamageType type, float value, string sourceId)
    {
        if (string.IsNullOrEmpty(sourceId)) return;

        RemoveResistanceModifier(sourceId);

        var modifier = new ResistanceModifier(sourceId, type, value, -1f);
        _activeModifiers.Add(modifier);

        OnResistanceChanged?.Invoke(type, GetResistance(type));
    }

    public void RemoveResistanceModifier(string sourceId)
    {
        if (string.IsNullOrEmpty(sourceId)) return;

        for (int i = _activeModifiers.Count - 1; i >= 0; i--)
        {
            if (_activeModifiers[i].SourceId == sourceId)
            {
                _activeModifiers.RemoveAt(i);
                OnResistanceChanged?.Invoke(_activeModifiers[i].Type, 
                                            GetResistance(_activeModifiers[i].Type));
            }
        }
    }

    public IReadOnlyDictionary<DamageType, float> GetAllResistances()
    {
        var result = new Dictionary<DamageType, float>();

        foreach (var kvp in _baseResistances)
        {
            result[kvp.Key] = GetResistance(kvp.Key);
        }

        return result;
    }

#if UNITY_EDITOR
    [ContextMenu("Debug/RefreshFromData")]
    private void DebugRefreshFromData()
    {
        InitializeResistances();
    }
#endif
}