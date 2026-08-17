using UnityEngine;

/// <summary>
/// Хранит информацию об активном эффекте.
/// </summary>
public class ActiveEffect
{
    public PotionEffect Effect { get; private set; }
    public float RemainingTime { get; set; }
    public bool IsExpired => RemainingTime <= 0;

    public Coroutine EffectCoroutine { get; set; }

    public ActiveEffect(PotionEffect effect, float duration)
    {
        Effect = effect;
        RemainingTime = duration;
    }

    /// <summary>
    /// Обновляет оставшееся время.
    /// </summary>
    public void Update(float deltaTime)
    {
        if (RemainingTime > 0)
            RemainingTime -= deltaTime;
    }
}