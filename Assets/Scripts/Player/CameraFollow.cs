using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    /// <summary>
    /// Ссылка на объект игрока.
    /// </summary>
    private Transform _target;

    private bool _hasTarget = false;

    /// <summary>
    /// Смещение камеры от игрока.
    /// </summary>
    private Vector3 _offset;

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

    private void FixedUpdate()
    {
        if (!_hasTarget || _target == null) return;

        // Вычисляем целевую позицию камеры.
        Vector3 targetCamPos = _target.position + _offset;

        //Вычисляем расстояние между камерой и целевым объектом (игроком).
        float distance = Vector3.Distance(transform.position, targetCamPos);

        // Рассчитываем динамическую скорость сглаживания.
        float smoothing = Mathf.Lerp(BaseSmoothing, MaxSmoothing, Mathf.Clamp01(distance / MaxDistance));

        //Перемещаем камеру к целевому объекту.
        transform.position = Vector3.Lerp(transform.position, targetCamPos, smoothing * Time.deltaTime);
    }

    private void OnEnable()
    {
        // Подписываемся на событие создания игрока
        PlayerEvents.OnPlayerSpawned += SetTarget;

        // Проверяем, не создан ли игрок уже
        FindPlayer();
    }

    private void OnDisable()
    {
        PlayerEvents.OnPlayerSpawned -= SetTarget;
    }

    private void FindPlayer()
    {
        var player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            SetTarget(player.transform);
        }
    }

    private void SetTarget(Transform playerTransform)
    {
        _target = playerTransform;
        _offset = transform.position - _target.position;
        _hasTarget = true;
        //Debug.Log("[CameraFollow] Target set to player");
    }
}
