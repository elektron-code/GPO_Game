using System;
using UnityEngine;

/// <summary>
/// Описывает сущность врага Hog.
/// </summary>
[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(HogAI))]
public class HogEntity : MonoBehaviour, IDamageable
{
    /// <summary>
    /// Объект scriptable object.
    /// </summary>
    [SerializeField] private EnemySO _enemySO;

    [SerializeField] private string _enemyID = "0002";

    [SerializeField] private float _currentHealth;

    private float _maxHealth;

    public string Name { get; set; } = "Hog";

    public float CurrentHealth => _currentHealth;

    public float MaxHealth => _maxHealth;

    /// <summary>
    /// Текущее здоровье врага.
    /// </summary>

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
        _maxHealth = _enemySO.enemyHealth;
        _currentHealth = MaxHealth;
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
    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        OnTakeHit?.Invoke(this, EventArgs.Empty);
        DetectDeath();
    }

    public void CheckKills(string enemyID)
    {
        foreach (QuestBase quest in QuestManager.Instance.ActiveQuests)
        {
            if (quest is KillQuest killQuest)
            {
                if (killQuest.Enemy.enemyID == enemyID)
                {
                    killQuest.CurrentAmount++;
                }
            }

            else if (quest is MultiStepQuest multiStepQuest)
            {
                foreach (var step in multiStepQuest.Steps)
                {
                    if (step.Atom.atomType == AtomType.ELIMINATE &&
                        step.enemyTarget.enemyID == enemyID && !step.IsCompleted)
                    {
                        step.currentCount++;
                        break;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Отслеживает момент смерти врага.
    /// </summary>
    private void DetectDeath()
    {
        if (_currentHealth <= 0)
        {
            QuestManager.OnEnemyKilled?.Invoke(_enemyID);
            Debug.Log("Смерть Hog");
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

    /*
    private void OnMouseDown()
    {
        if (Input.GetMouseButtonDown(0))
        {
            QuestManager.OnEnemyKilled?.Invoke(_enemyID);
            Debug.Log("Нажатие на Hog");
            //CheckKills(_enemyID);
            Destroy(gameObject);
        }
    }*/
}
