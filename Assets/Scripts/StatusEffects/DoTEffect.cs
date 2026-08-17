using System.Collections;
using UnityEngine;

public class DoTEffect : StatusEffect
{
    public DoTEffect(float duration, float power, float basePower, StatusEffectLevel level)
        : base(duration, power, basePower, level)
    {
        _name = "Периодический урон";

        _description = $"Наносит {power} урона каждую секунду в течение {duration} сек";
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

        while (elapsed < base._duration)
        {
            // Наносим урон
            health.TakeDamage(base._effectPower);

            // Ждем следующего тика
            yield return new WaitForSeconds(tickRate);

            elapsed += tickRate;
        }
    }
}