using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    /// <summary>
    /// Ссылка на объект игрока.
    /// </summary>
    public Transform Target;

    /// <summary>
    /// Скорость сглаживания.
    /// </summary>
    public float BaseSmoothing = 5f;

    /// <summary>
    /// Максимальная скорость сглаживания.
    /// </summary>
    public float MaxSmoothing = 20f;

    /// <summary>
    /// Расстояние, при котором достигается maxSmoothing.
    /// </summary>
    public float MaxDistance = 10f; 

    /// <summary>
    /// Смещение камеры от игрока.
    /// </summary>
    Vector3 Offset; 

    void Start()
    {
        // Вычисляем начальное смещение.
        Offset = transform.position - Target.position;
    }

    void FixedUpdate()
    {
        // Вычисляем целевую позицию камеры.
        Vector3 targetCamPos = Target.position + Offset;

        //Вычисляем расстояние между камерой и целевым объектом (игроком).
        float distance = Vector3.Distance(transform.position, targetCamPos);

        // Рассчитываем динамическую скорость сглаживания.
        float smoothing = Mathf.Lerp(BaseSmoothing, MaxSmoothing, Mathf.Clamp01(distance / MaxDistance));

        //Перемещаем камеру к целевому объекту.
        transform.position = Vector3.Lerp(transform.position, targetCamPos, smoothing * Time.deltaTime);
    }
}
