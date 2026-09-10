using UnityEngine;
using System.Collections.Generic;
using PrimeTween;
using VContainer;
using VContainer.Unity;

/// <summary>
/// Универсальный компонент для выпадения лута.
/// Используется на ресурсах, врагах и тд.
/// </summary>
public class LootComponent : MonoBehaviour
{
    [Header("Loot Table")]
    [SerializeField] private List<LootEntry> _lootEntries = new List<LootEntry>();

    [Header("Drop Settings")]
    [SerializeField] private bool _useDropAnimation = true;
    [SerializeField] private float _minDropDistance = 0.4f;
    [SerializeField] private float _maxDropDistance = 1f;
    [SerializeField] private float _dropDelay = 0f;

    [Header("Animation")]
    [SerializeField] private float _jumpDuration = 1.5f;
    [SerializeField] private float _glideDistance = 0.05f;

    [Header("Sound")]
    [SerializeField] private string _dropSoundId = "ItemDrop";
    [SerializeField] private float _dropSoundVolume = 0.7f;

    [Inject] private IObjectResolver _container;
    [Inject] private ISFXPlayer _sfxPlayer;
    [Inject] private GameObject _worldItemPrefab;

    /// <summary>
    /// Выбрасывает лут в текущей позиции объекта.
    /// </summary>
    public void DropLoot()
    {
        foreach (var entry in _lootEntries)
        {
            if (entry == null || string.IsNullOrEmpty(entry.ItemId)) continue;

            // Проверка шанса
            if (Random.value > entry.DropChance) continue;

            // Количество предметов
            int amount = Random.Range(entry.MinAmount, entry.MaxAmount + 1);

            // Создаём предметы
            for (int i = 0; i < amount; i++)
            {
                SpawnWorldItem(entry.ItemId, 1, transform.position);
            }
        }

        // Звук
        if (!string.IsNullOrEmpty(_dropSoundId))
        {
            _sfxPlayer?.PlaySFX(_dropSoundId, transform.position, _dropSoundVolume);
        }
    }

    /// <summary>
    /// Добавляет запись в таблицу лута.
    /// Для динамического добавления лута.
    /// </summary>
    public void AddLootEntry(string itemId, float chance = 1f, int minAmount = 1, int maxAmount = 1)
    {
        _lootEntries.Add(new LootEntry
        {
            ItemId = itemId,
            DropChance = chance,
            MinAmount = minAmount,
            MaxAmount = maxAmount
        });
    }

    /// <summary>
    /// Проверяет, есть ли лут.
    /// </summary>
    public bool HasLoot()
    {
        return _lootEntries.Count > 0;
    }

    /// <summary>
    /// Создаёт один предмет в мире с анимацией выпадения.
    /// </summary>
    private void SpawnWorldItem(string itemId, int amount, Vector3 position)
    {
        if (_worldItemPrefab == null)
        {
            Debug.LogError($"[LootComponent] WorldItem prefab is null on {gameObject.name}");
            return;
        }

        // Создаём объект через DI
        GameObject dropped = _container.Instantiate(_worldItemPrefab, position, Quaternion.identity);
        WorldItem worldItem = dropped.GetComponent<WorldItem>();

        if (worldItem == null)
        {
            Debug.LogError($"[LootComponent] WorldItem component not found on prefab");
            Destroy(dropped);
            return;
        }

        // Устанавливаем предмет
        worldItem.SetItem(itemId, amount);

        // Анимация выпадения
        if (_useDropAnimation)
        {
            AnimateDrop(dropped, position);
        }
    }

    /// <summary>
    /// Анимация выпадения предмета с подскоками и скольжением.
    /// Воспроизводит поведение из MineableResource.
    /// </summary>
    private void AnimateDrop(GameObject item, Vector3 startPosition)
    {
        if (item == null) return;

        Vector2 startPos = startPosition;

        // Случайное направление (угол от 0 до 360 градусов)
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;

        float distance = Random.Range(_minDropDistance, _maxDropDistance);
        Vector2 endPos = startPos + (direction * distance);

        // Принудительно устанавливаем начальную позицию
        item.transform.position = startPos;

        // Анимация перемещения по X и Y одновременно
        Sequence jumpSequence = Sequence.Create()
            .Group(Tween.PositionX(item.transform,
                startValue: startPos.x,
                endValue: endPos.x,
                duration: _jumpDuration,
                ease: Ease.InOutQuad))
            .Group(Tween.PositionY(item.transform,
                startValue: startPos.y,
                endValue: endPos.y,
                duration: _jumpDuration,
                ease: Ease.InOutQuad))
            .Group(CreateBounceSequence(item.transform, startPos.y, endPos.y))
            .Chain(CreateGlideAnimation(item.transform, endPos, direction));
    }

    /// <summary>
    /// Создаёт последовательность подскоков (3 отскока с уменьшающейся высотой).
    /// </summary>
    private Sequence CreateBounceSequence(Transform target, float startY, float endY)
    {
        if (target == null) return Sequence.Create();

        var bounces = new[] { 1f, 0.6f, 0.2f };
        var durations = new[] { 0.3f, 0.25f, 0.2f };

        var sequence = Sequence.Create();

        for (int i = 0; i < bounces.Length; i++)
        {
            float progress = (float)(i + 1) / bounces.Length;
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

    /// <summary>
    /// Создаёт анимацию небольшого скольжения после приземления.
    /// </summary>
    private Sequence CreateGlideAnimation(Transform target, Vector2 endPos, Vector2 direction)
    {
        if (target == null) return Sequence.Create();

        Vector2 glideEnd = endPos + (direction * _glideDistance);

        return Sequence.Create()
            .Group(Tween.PositionX(target,
                startValue: endPos.x,
                endValue: glideEnd.x,
                duration: 1f,
                ease: Ease.OutQuad))
            .Group(Tween.PositionY(target,
                startValue: endPos.y,
                endValue: glideEnd.y,
                duration: 1f,
                ease: Ease.OutQuad));
    }
}