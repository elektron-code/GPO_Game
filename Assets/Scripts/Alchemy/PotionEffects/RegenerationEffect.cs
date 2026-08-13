using System.Collections;
using UnityEngine;

public class RegenerationEffect : PotionEffect
{
    public RegenerationEffect(float power)
        : base(power)
    {
        _name = "Регенерация";
        _description = $"Восстанавливает здоровье каждую секунду";
    }

    public override void Use(GameObject target)
    {
        MonoBehaviour mono = target.GetComponent<MonoBehaviour>();
        mono.StartCoroutine(EffectRoutine(target, _duration, _power));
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
