using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public abstract class MineableResource : MonoBehaviour, IMineable
{
    [Header("Resource Settings")]
    [SerializeField] protected float _maxHealth = 10f;
    [SerializeField] protected string _dropItemId;
    [SerializeField] protected int _dropMinAmount = 1;
    [SerializeField] protected int _dropMaxAmount = 1;
    [SerializeField] protected GameObject _worldItemPrefab; // префаб WorldItem

    protected float _currentHealth;
    public abstract ToolType RequiredToolType { get; }

    protected virtual void Start()
    {
        _currentHealth = _maxHealth;
        // Убедимся, что у объекта выставлен тег "Mineable"
        if (!CompareTag("Mineable"))
        {
            Debug.LogWarning($"{name} has no 'Mineable' tag. Please assign it.");
            tag = "Mineable";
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
        if (_worldItemPrefab == null)
        {
            Debug.LogError($"WorldItemPrefab not set on {name}");
            return;
        }

        int amount = Random.Range(_dropMinAmount, _dropMaxAmount + 1);

        for (int i = 0; i < amount; i++)
        {
            GameObject dropped = Instantiate(_worldItemPrefab, transform.position, Quaternion.identity);
            WorldItem worldItem = dropped.GetComponent<WorldItem>();


            if (worldItem != null)
            {
                worldItem.SetItem(_dropItemId, 1);
            }

            // Небольшой разброс
            Rigidbody2D rb = dropped.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 randomDir = Random.insideUnitCircle.normalized;
                rb.AddForce(randomDir * 2f, ForceMode2D.Impulse);
            }
        }
    }

    public bool CanMine => _currentHealth > 0;
}