using System.Collections;
using UnityEngine;

public class RegenerationEffect : PotionEffect
{
    public RegenerationEffect(float duration, float power)
        : base(duration, power)
    {
        _name = "Регенерация";
        _description = $"Восстанавливает {power} здоровья каждую секунду в течении {duration} секунд";
    }

    public override void Use(GameObject target)
    {
        MonoBehaviour mono = target.GetComponent<MonoBehaviour>();
        mono.StartCoroutine(EffectRoutine(target, _duration, _power));
    }

    private IEnumerator EffectRoutine(GameObject target, float time, float power)
    {
        target.GetComponent<Health>().ModifyRegerationValue(power);

        yield return new WaitForSeconds(time);

        target.GetComponent<Health>().ModifyRegerationValue(-power);
    }
}
