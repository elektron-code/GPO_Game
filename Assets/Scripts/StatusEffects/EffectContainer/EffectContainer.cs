using NUnit.Framework.Internal;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Управляет активными эффектами на объекте.
/// </summary>
public class EffectContainer : MonoBehaviour
{
    private List<ActiveEffect> _activeEffects = new List<ActiveEffect>();

    private float _updateInterval = 1f; // ограничиваем частоту вызовов Update 
    private float _updateTimer = 0f;

    public event System.Action<ActiveEffect> OnEffectAdded;
    public event System.Action<ActiveEffect> OnEffectRemoved;

    public IReadOnlyList<ActiveEffect> GetActiveEffects() => _activeEffects;

    /// <summary>
    /// Применяет эффект к объекту.
    /// </summary>
    public void ApplyEffect(StatusEffect effect, GameObject user)
    {
        if (effect == null) return;

        // Проверяем, есть ли уже такой эффект
        var existing = _activeEffects.Find(e => e.Effect.GetName == effect.GetName);

        if (existing != null)
        {
            // Удаляем старый эффект
            RemoveEffect(existing, user);
        }

        var activeEffect = new ActiveEffect(effect);
        // Добавляем новый эффект
        _activeEffects.Add(activeEffect);

        // Применяем эффект мгновенно (если есть мгновенное действие)
        if (effect.GetDuration == 0)
        {
            effect.Use(user);
        }
        else
        {
            activeEffect.EffectCoroutine = StartCoroutine(effect.EffectRoutine(user));
            OnEffectAdded?.Invoke(activeEffect);
        }
    }

    /// <summary>
    /// Удаляет эффект по имени.
    /// </summary>
    private void RemoveEffect(ActiveEffect effect, GameObject user = null)
    {
        if (effect != null)
        {
            if (effect.EffectCoroutine != null)
                StopCoroutine(effect.EffectCoroutine);

            if (user != null)
                effect.Effect.Cancel(user);

            _activeEffects.Remove(effect);

            OnEffectRemoved?.Invoke(effect);
        }
    }

    private void Update()
    {
        _updateTimer += Time.deltaTime;
        if (_updateTimer < _updateInterval) return;
        
        // Обновляем все эффекты
        for (int i = _activeEffects.Count - 1; i >= 0; i--)
        {
            var active = _activeEffects[i];
            active.Update(_updateTimer);

            // Если эффект истёк
            if (active.IsExpired)
            {
                RemoveEffect(active);
                OnEffectRemoved?.Invoke(active);
            }
        }

        _updateTimer = 0f;
    }
}