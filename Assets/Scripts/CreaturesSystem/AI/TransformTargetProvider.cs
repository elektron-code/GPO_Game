using UnityEngine;

/// <summary>
/// Простая тестовая реализация ICreatureTargetProvider.
///
/// Возвращает Transform, заданный в Inspector.
/// Проверяет, находится ли цель в заданном радиусе.
///
/// Это временный источник цели для первого этапа. В полноценной системе
/// его место займёт система восприятия мира и выбора подходящей цели.
/// </summary>
public class TransformTargetProvider : MonoBehaviour, ICreatureTargetProvider
{
    [SerializeField]
    private Transform _target;

    [Tooltip("Радиус обнаружения цели")]
    [SerializeField]
    private float _detectionRadius = 5f;

    public bool HasTarget
    {
        get
        {
            if (_target == null) return false;

            float sqrDistance = ((Vector2)_target.position - (Vector2)transform.position).sqrMagnitude;
            return sqrDistance <= _detectionRadius * _detectionRadius;
        }
    }

    public Vector2 TargetPosition => _target != null ? _target.position : default;

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);
    }
#endif
}