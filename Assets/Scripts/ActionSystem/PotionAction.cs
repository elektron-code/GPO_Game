using UnityEngine;

public class PotionAction : IItemAction
{
    private readonly Potion _potion;
    private float _lastUseTime;
    private readonly float _cooldown = 0.5f; // Можно вынести в параметры зелья позже

    private const string _drinkSoundName = "DrinkPotion";

    public float Cooldown => _cooldown;

    public PotionAction(Potion potion)
    {
        _potion = potion;
    }

    public bool CanPerform(GameObject user)
    {
        // Проверяем, прошёл ли кулдаун
        if (Time.time - _lastUseTime < Cooldown) return false;

        // Проверяем, что user жив (можно добавить другие проверки)
        var health = user.GetComponent<IHealthData>();
        if (health != null && health.IsDead) return false;

        return true;
    }

    public void Perform(GameObject user, ISFXPlayer sfxPlayer = null)
    {
        _lastUseTime = Time.time;

        // Получаем эффект зелья
        StatusEffect effect = _potion.GetPotionEffect;
        if (effect == null)
        {
            // эффект зелья не определён
            return;
        }

        // Получаем или создаём EffectContainer
        var container = user.GetComponent<EffectContainer>();
        if (container == null)
        {
            container = user.AddComponent<EffectContainer>();
        }

        // Применяем эффект через контейнер
        container.ApplyEffect(effect, user);

        // Воспроизводим звук
        if (sfxPlayer != null)
        {
            sfxPlayer.PlaySFX(_drinkSoundName, user.transform.position);
        }
    }
}
