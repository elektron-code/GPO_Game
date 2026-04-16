using UnityEngine;

/// <summary>
/// Процедурная анимации атаки
/// </summary>
public class Attack : MonoBehaviour
{
    /// <summary>
    /// Исходная локальная позиция
    /// </summary>
    private Vector3 initialLocalPos;

    /// <summary>
    /// Флаг на атаку
    /// </summary>
    private bool _attacking = false;

    /// <summary>
    /// Координаты кости руки
    /// </summary>
    public Transform handBone;

    /// <summary>
    /// Координаты игрока
    /// </summary>    
    public Transform player;

    /// <summary>
    /// Cкорость приближения руки
    /// </summary>
    public float reachSpeed = 20f;

    /// <summary>
    /// Дальность атаки
    /// </summary>
    public float maxReachDistance = 5f;

    /// <summary>
    /// Cкорость возвращения в начальное состояние
    /// </summary>
    public float returnSpeed = 20f;    

    void Start()
    {
        initialLocalPos = handBone.localPosition;
    }

    void Update()
    {
        Vector3 handPos = handBone.position;
        Vector3 playerPos = player.position;

        if (_attacking)
        {
            // направление к игроку
            Vector3 dir = (playerPos - handPos).normalized;

            // ограниченная дистанция
            Vector3 targetWorldPos = handPos + dir * maxReachDistance;

            // двигаем руку в мировых координатах
            handBone.position = Vector3.Lerp(
                handBone.position,
                targetWorldPos,
                Time.deltaTime * reachSpeed
            );
        }
        else
        {
            // возвращаем руку в локальную позицию
            handBone.localPosition = Vector3.Lerp(
                handBone.localPosition,
                initialLocalPos,
                Time.deltaTime * returnSpeed
            );
        }


        if (Input.GetKeyDown(KeyCode.X))
        {
            StartAttack();
        }

        if (Input.GetKeyDown(KeyCode.V))
        {
            EndAttack();
        }
    }

    /// <summary>
    /// Ставит флаг на начало атаки
    /// </summary>
    public void StartAttack()
    {
        _attacking = true;
    }

    /// <summary>
    /// Ставит флаг на завершение атаки
    /// </summary>
    public void EndAttack()
    {
        _attacking = false;
    }
}
