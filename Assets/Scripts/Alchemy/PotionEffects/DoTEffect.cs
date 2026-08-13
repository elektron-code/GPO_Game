using System.Collections;
using UnityEngine;

public class DoTEffect : PotionEffect
{
    public DoTEffect(float power)
        : base(power)
    {
        _name = "Периодический урон";

        _description =  $"Наносит урон каждую секунду";
    }

    public override void Use(GameObject target)
    {
        MonoBehaviour mono = target.GetComponent<MonoBehaviour>();
        mono.StartCoroutine(EffectRoutine(target, _duration, _power));
    }

    private IEnumerator EffectRoutine(GameObject target, float time, float power)
    {
        Health health = target.GetComponent<Health>();

        float elapsed = 0f;
        float tickRate = 1f; // Раз в секунду

        while (elapsed < _duration)
        {
            // Наносим урон
            health.TakeDamage(_power);

            // Ждем следующего тика
            yield return new WaitForSeconds(tickRate);

            elapsed += tickRate;
        }
    }
}
