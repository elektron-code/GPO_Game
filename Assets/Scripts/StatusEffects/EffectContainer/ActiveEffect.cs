using UnityEngine;

/// <summary>
/// Хранит информацию об активном эффекте.
/// </summary>
public class ActiveEffect
{
    public StatusEffect Effect { get; private set; }
    public float RemainingTime { get; set; }
    public bool IsExpired => RemainingTime <= 0;

    public Coroutine EffectCoroutine { get; set; }

    public event System.Action<float> OnTimeChanged;

    public ActiveEffect(StatusEffect effect)
    {
        Effect = effect;
        RemainingTime = effect.GetDuration;
    }

    /// <summary>
    /// Обновляет оставшееся время.
    /// </summary>
    public void Update(float deltaTime)
    {
        if (RemainingTime > 0)
            RemainingTime -= deltaTime;
        OnTimeChanged?.Invoke(RemainingTime);
    }
}