using System.Collections;
using UnityEngine;

public class PoisonDoTEffect : StatusEffect
{
    public PoisonDoTEffect(float duration, float power, float basePower, StatusEffectLevel level)
        : base(duration, power, basePower, level)
    {
        _name = "Отравление";

        _description = $"Наносит {power} урона ядом каждую секунду в течение {duration} сек";
    }

    public override void Use(GameObject target)
    {
        MonoBehaviour mono = target.GetComponent<MonoBehaviour>();
        mono.StartCoroutine(EffectRoutine(target));
    }

    public override IEnumerator EffectRoutine(GameObject target)
    {
        IDamageable health = target.GetComponent<IDamageable>();

        float elapsed = 0f;
        float tickRate = 1f; // Раз в секунду

        while (elapsed < _duration)
        {
            // Наносим урон
            health.TakeDamage(_effectPower, DamageType.Poison);

            // Ждем следующего тика
            yield return new WaitForSeconds(tickRate);

            elapsed += tickRate;
        }
    }
}