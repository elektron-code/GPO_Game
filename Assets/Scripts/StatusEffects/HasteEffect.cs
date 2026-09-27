using System.Collections;
using UnityEngine;

public class HasteEffect : StatusEffect
{
    public HasteEffect(float duration, float power, float basePower, StatusEffectLevel level)
        : base(duration, power, basePower, level)
    {
        _name = "Ускорение";
        _description = $"Увеличивает скорость передвижения на {power} единиц в течении {duration} секунд";
    }

    public override void Use(GameObject target)
    {
        MonoBehaviour mono = target.GetComponent<MonoBehaviour>();
        mono.StartCoroutine(EffectRoutine(target));
    }

    // Позже вынести логику скорости передвижения в отдельный интерфейс.
    public override IEnumerator EffectRoutine(GameObject target)
    {
        target.GetComponent<PlayerMovement>().ModifyMovementSpeed(_effectPower);

        yield return new WaitForSeconds(_duration);

        Cancel(target);
    }

    public override void Cancel(GameObject target)
    {
        target.GetComponent<PlayerMovement>().ModifyMovementSpeed(-_effectPower);
    }
}