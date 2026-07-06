using UnityEngine;
using PrimeTween;

[RequireComponent(typeof(Collider2D))]
public abstract class MineableResource : MonoBehaviour, IMineable
{
    [Header("Resource Settings")]
    [SerializeField] protected float _maxHealth = 10f;
    [SerializeField] protected string _dropItemId;
    [SerializeField] protected int _dropMinAmount = 1;
    [SerializeField] protected int _dropMaxAmount = 1;
    [SerializeField] protected GameObject _worldItemPrefab;

    // Настройки выпадения предмета
    private float _minDistance = 0.4f;
    private float _maxDistance = 1f;
    private float _glideDistance = 0.05f;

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

            worldItem?.SetItem(_dropItemId, 1);

            worldItem.CurrentSequence = JumpAnimation(dropped.transform);
        }
    }

    private Sequence JumpAnimation(Transform target)
    {
        if (target == null) return Sequence.Create();

        Vector2 startPos = target.position;

        // Случайное направление (угол от 0 до 360 градусов)
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;

        float distance = Random.Range(_minDistance, _maxDistance);
        Vector2 endPos = startPos + (direction * distance);

        // Запускаем анимацию перемещения по X и Y одновременно
        return Sequence.Create()
            .Group(Tween.PositionX(target,
                startValue: startPos.x,
                endValue: endPos.x,
                duration: 1.5f,
                ease: Ease.InOutQuad))
            .Group(Tween.PositionY(target,
                startValue: startPos.y,
                endValue: endPos.y,
                duration: 1.5f,
                ease: Ease.InOutQuad))
            .Group(CreateBounceSequence(target, startPos.y, endPos.y))
            .Chain(Glide(target, endPos, direction)); 
    }

    private Sequence CreateBounceSequence(Transform target, float startY, float endY)
    {
        if (target == null) return Sequence.Create();

        var bounces = new[] { 1f, 0.6f, 0.2f };
        var durations = new[] { 0.3f, 0.25f, 0.2f };

        var sequence = Sequence.Create();

        // Для каждого прыжка вычисляем базовый уровень Y с учетом движения вверх/вниз
        for (int i = 0; i < bounces.Length; i++)
        {
            // Прогресс прыжка (0 = начало, 1 = конец)
            float progress = (float)(i + 1) / bounces.Length;
            // Текущий базовый уровень Y (интерполяция между startY и endY)
            float currentBaseY = Mathf.Lerp(startY, endY, progress);

            sequence.Chain(Tween.PositionY(target,
                startValue: currentBaseY,
                endValue: currentBaseY + bounces[i],
                duration: durations[i],
                ease: Ease.OutQuad))
            .Chain(Tween.PositionY(target,
                startValue: currentBaseY + bounces[i],
                endValue: currentBaseY,
                duration: durations[i],
                ease: Ease.InQuad));
        }
        return sequence;
    }

    private Sequence Glide(Transform target, Vector2 startPos, Vector2 direction)
    {
        if (target == null) return Sequence.Create();

        Vector2 endPos = startPos + (direction * _glideDistance);

        var sequence = Sequence.Create();

        sequence.Group(Tween.PositionX(target,
                startValue: startPos.x,
                endValue: endPos.x,
                duration: 1f,
                ease: Ease.OutQuad))
            .Group(Tween.PositionY(target,
                startValue: startPos.y,
                endValue: endPos.y,
                duration: 1f,
                ease: Ease.OutQuad));

        return sequence;
    }
}