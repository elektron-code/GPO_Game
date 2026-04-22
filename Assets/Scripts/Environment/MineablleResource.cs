using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public abstract class MineableResource : MonoBehaviour, IMineable
{
    [Header("Resource Settings")]
    [SerializeField] protected float _maxHealth = 10f;
    [SerializeField] protected string _dropItemId;      // ID предмета, который выпадает
    [SerializeField] protected int _dropAmount = 1;     // Количество предметов
    [SerializeField] protected GameObject _itemPrefab;   // Префаб WorldItem (назначается в инспекторе)

    protected float _currentHealth;

    protected virtual void Start()
    {
        _currentHealth = _maxHealth;
    }

    public virtual void Mine(float power, GameObject miner)
    {
        _currentHealth -= power;
        Debug.Log($"{name} took {power} damage, remaining {_currentHealth}");

        if (_currentHealth <= 0)
        {
            DropLoot();
            Destroy(gameObject);
        }
    }

    protected virtual void DropLoot()
    {
        // Используем существующий префаб WorldItem (например, через глобальный менеджер)
        if (_itemPrefab == null)
        {
            Debug.LogError($"ItemPrefab not assigned for {name}");
            return;
        }

        // Создаём объект в мире на позиции ресурса
        GameObject droppedItem = Instantiate(_itemPrefab, transform.position, Quaternion.identity);
        WorldItem worldItem = droppedItem.GetComponent<WorldItem>();

        if (worldItem != null)
        {
            worldItem.SetItem(_dropItemId, _dropAmount);
        }

        // Добавляем случайный разброс (опционально)
        Rigidbody2D rb = droppedItem.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 randomDirection = Random.insideUnitCircle.normalized;
            rb.AddForce(randomDirection * 2f, ForceMode2D.Impulse);
        }
    }

    public bool CanMine => _currentHealth > 0;
}