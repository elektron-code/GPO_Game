using System.Collections;
using UnityEngine;

public class RegenerationEffect : StatusEffect
{
    public RegenerationEffect(float duration, float power, float basePower, StatusEffectLevel level)
        : base(duration, power, basePower, level)
    {
        _name = "Регенерация";
        _description = $"Восстанавливает {power} здоровья каждую секунду в течении {duration} секунд";
    }

    public override void Use(GameObject target)
    {
        MonoBehaviour mono = target.GetComponent<MonoBehaviour>();
        mono.StartCoroutine(EffectRoutine(target));
    }

    public override IEnumerator EffectRoutine(GameObject target)
    {
        IDamageable health = target.GetComponent<IDamageable>();
        if (health == null) yield break;
        float elapsedTime = 0f;

        // Используем WaitForSeconds с меньшим интервалом для более точного отсчета
        WaitForSeconds wait = new WaitForSeconds(1f);

        while (elapsedTime < _duration)
        {
            // Лечим каждую секунду
            health.Heal(_effectPower);

            // Ждем 1 секунду
            yield return wait;

            // Увеличиваем прошедшее время
            elapsedTime += 1f;
        }
    }
}