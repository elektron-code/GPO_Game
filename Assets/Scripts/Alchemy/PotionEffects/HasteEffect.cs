using System.Collections;
using UnityEngine;

public class HasteEffect : PotionEffect
{
    public HasteEffect(float duration, float power, float basePower, PotionLevel level)
        : base(duration, power, basePower, level)
    {
        _name = "Ускорение";
        _description = $"Увеличивает скорость передвижения на {power} единиц в течении {duration} секунд";
    }

    public override void Use(GameObject target)
    {
        MonoBehaviour mono = target.GetComponent<MonoBehaviour>();
        mono.StartCoroutine(EffectRoutine(target, _duration, _effectPower));
    }

    // Позже вынести логику скорости передвижения в отдельный интерфейс.
    private IEnumerator EffectRoutine(GameObject target, float time, float power)
    {
        target.GetComponent<PlayerMovement>().ModifyMovementSpeed(power);

        yield return new WaitForSeconds(time);

        target.GetComponent<PlayerMovement>().ModifyMovementSpeed(-power);
    }
}