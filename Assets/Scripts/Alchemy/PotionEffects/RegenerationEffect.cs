using System.Collections;
using UnityEngine;

public class RegenerationEffect : PotionEffect
{
    public RegenerationEffect(float duration, float power, float basePower, PotionLevel level)
        : base(duration, power, basePower, level)
    {
        _name = "Регенерация";
        _description = $"Восстанавливает {power} здоровья каждую секунду в течении {duration} секунд";
    }

    public override void Use(GameObject target)
    {
        MonoBehaviour mono = target.GetComponent<MonoBehaviour>();
        mono.StartCoroutine(EffectRoutine(target, _duration, _effectPower));
    }

    private IEnumerator EffectRoutine(GameObject target, float time, float power)
    {
        IDamageable health = target.GetComponent<IDamageable>();
        float elapsedTime = 0f;

        // Используем WaitForSeconds с меньшим интервалом для более точного отсчета
        WaitForSeconds wait = new WaitForSeconds(1f);

        while (elapsedTime < time)
        {
            // Лечим каждую секунду
            health.Heal(power);

            // Ждем 1 секунду
            yield return wait;

            // Увеличиваем прошедшее время
            elapsedTime += 1f;
        }
    }
}