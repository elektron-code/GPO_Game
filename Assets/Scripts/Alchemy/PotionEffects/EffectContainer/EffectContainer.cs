using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Управляет активными эффектами на объекте.
/// </summary>
public class EffectContainer : MonoBehaviour
{
    private List<ActiveEffect> _activeEffects = new List<ActiveEffect>();

    private float _updateInterval = 0.2f; // ограничиваем частоту вызовов Update 
    private float _updateTimer = 0f;

    /// <summary>
    /// Применяет эффект к объекту.
    /// </summary>
    public void ApplyEffect(PotionEffect effect, GameObject user)
    {
        if (effect == null) return;

        // Проверяем, есть ли уже такой эффект
        var existing = _activeEffects.Find(e => e.Effect.GetName == effect.GetName);

        if (existing != null)
        {
            // Удаляем старый эффект
            RemoveEffect(existing);
        }

        var activeEffect = new ActiveEffect(effect, effect.GetDuration);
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
        }
    }

    /// <summary>
    /// Удаляет эффект по имени.
    /// </summary>
    private void RemoveEffect(ActiveEffect effect)
    {
        if (effect != null)
        {
            StopCoroutine(effect.EffectCoroutine);

            _activeEffects.Remove(effect);
        }
    }

    private void Update()
    {
        _updateTimer += Time.deltaTime;
        if (_updateTimer < _updateInterval) return;
        _updateTimer = 0f;

        // Обновляем все эффекты
        for (int i = _activeEffects.Count - 1; i >= 0; i--)
        {
            var active = _activeEffects[i];
            active.Update(Time.deltaTime);

            // Если эффект истёк
            if (active.IsExpired)
            {
                if(active.EffectCoroutine != null)
                    StopCoroutine(active.EffectCoroutine);
                _activeEffects.RemoveAt(i);
            }
        }
    }
}