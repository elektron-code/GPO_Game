using System.Collections;
using UnityEngine;

public class PoisonDoTEffect : PotionEffect
{
    public PoisonDoTEffect(float duration, float power, float basePower, PotionLevel level)
        : base(duration, power, basePower, level)
    {
        _name = "Отравление";

        _description = $"Наносит {power} урона ядом каждую секунду в течение {duration} сек";
    }

    public override void Use(GameObject target)
    {
        MonoBehaviour mono = target.GetComponent<MonoBehaviour>();
        mono.StartCoroutine(EffectRoutine(target, _duration, _effectPower));
    }

    private IEnumerator EffectRoutine(GameObject target, float time, float power)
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