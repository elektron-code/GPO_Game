using System.Collections;
using UnityEngine;

public class SpeedBoostEffect : PotionEffect
{
    public SpeedBoostEffect(float duration, float power)
        : base(duration, power)
    {
        if (power <= 0)
        {
            _name = "Замедление";
        }
        else
        {
            _name = "Ускорение";
        }
        _description = "Изменяет скорость передвижения";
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
