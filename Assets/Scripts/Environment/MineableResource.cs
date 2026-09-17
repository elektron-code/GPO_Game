using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public abstract class MineableResource : MonoBehaviour, IMineable
{
    [Header("Resource Settings")]
    [SerializeField] protected float _maxHealth = 10f;

    [Header("Loot")]
    [SerializeField] protected LootComponent _lootComponent;

    protected float _currentHealth;
    public abstract ToolType RequiredToolType { get; }
    public bool CanMine => _currentHealth > 0;

    protected virtual void Start()
    {
        _currentHealth = _maxHealth;

        // Убедимся, что у объекта выставлен тег "Mineable"
        if (!CompareTag("Mineable"))
        {
            Debug.LogWarning($"{name} has no 'Mineable' tag. Please assign it.");
            tag = "Mineable";
        }

        // Если LootComponent не назначен — добавляем и настраиваем
        if (_lootComponent == null)
        {
            _lootComponent = GetComponent<LootComponent>();
            if (_lootComponent == null)
            {
                _lootComponent = gameObject.AddComponent<LootComponent>();
            }
        }
    }

    public virtual void Mine(float power, GameObject miner)
    {
        _currentHealth -= power;
        Debug.Log($"{name} damaged by {power}, health: {_currentHealth}");

        if (_currentHealth <= 0)
        {
            DropLoot();
            Destroy(gameObject);
        }
    }

    protected virtual void DropLoot()
    {
        if (_lootComponent != null && _lootComponent.HasLoot())
        {
            _lootComponent.DropLoot();
        }
    }
}