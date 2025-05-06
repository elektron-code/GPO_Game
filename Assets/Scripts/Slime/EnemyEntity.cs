using System;
using UnityEngine;

/// <summary>
/// Описывает сущность врага.
/// </summary>
[RequireComponent (typeof(PolygonCollider2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(EnemyAI))]

public class EnemyEntity : MonoBehaviour
{
    /// <summary>
    /// Объект scriptable object.
    /// </summary>
    [SerializeField] private EnemySO _enemySO;

    /// <summary>
    /// Текущее здоровье врага.
    /// </summary>
    [SerializeField] private int _currentHealth;

    /// <summary>
    /// PolygonCollider.
    /// </summary>
    private PolygonCollider2D _polygonCollider2D;

    /// <summary>
    /// Событие получения урона врагом.
    /// </summary>
    public event EventHandler OnTakeHit;

    private void Awake()
    {
        _polygonCollider2D = GetComponent<PolygonCollider2D>();
    }

    private void Start()
    {
        _currentHealth = _enemySO.enemyHealth;
    }

    /// <summary>
    /// Отслеживает аттаку врага.
    /// </summary>
    /// <param name="collision"></param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Attack");    
    }

    /// <summary>
    /// Отслеживает получение урона врагом.
    /// </summary>
    /// <param name="damage"></param>
    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        OnTakeHit?.Invoke(this, EventArgs.Empty);
        DetectDeath();
    }

    /// <summary>
    /// Отслеживает момент смерти врага.
    /// </summary>
    private void DetectDeath()
    {
        if (_currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Выключает PolygonCollider.
    /// </summary>
    public void PolygonColliderTurnOff()
    {
        _polygonCollider2D.enabled = false;
    }

    /// <summary>
    /// Включает PolygonCollider.
    /// </summary>
    public void PolygonColliderTurnOn()
    {
        _polygonCollider2D.enabled = true;
    }
}
