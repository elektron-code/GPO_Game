using System.Collections;
using UnityEngine;

public class HasteEffect : PotionEffect
{
    public HasteEffect(float duration, float power, PotionLevel level)
        : base(duration, power, level)
    {
        _name = "Ускорение";
        _description = $"Увеличивает скорость передвижения на {power} единиц в течении {duration} секунд";
    }

    public override void Use(GameObject target)
    {
        MonoBehaviour mono = target.GetComponent<MonoBehaviour>();
        mono.StartCoroutine(EffectRoutine(target, _duration, _power));
    }

    private IEnumerator EffectRoutine(GameObject target, float time, float power)
    {
        target.GetComponent<PlayerMovement>().ModifyMovementSpeed(power);

        yield return new WaitForSeconds(time);

        target.GetComponent<PlayerMovement>().ModifyMovementSpeed(-power);
    }
}