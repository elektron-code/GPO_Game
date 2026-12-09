using UnityEngine;
using VContainer;
using PrimeTween;

/// <summary>
/// Управляет подбором предметов в мире.
/// </summary>
public class ItemCollector : MonoBehaviour
{
    [Inject] private IInventory _inventory;
    [Inject] private InventoryUIManager _inventoryUIManager;
    [Inject] private IPickupPopupService _pickupPopupService;

    [SerializeField] private float _attractSpeed = 4f;
    [SerializeField] private float _attractRadius = 2f;

    private float _checkInterval = 0.1f;
    private float _checkTimer = 0f;

    private void Update()
    {
        // Ограничиваем частоту проверки до 10 раз в секунду
        _checkTimer += Time.deltaTime;
        if (_checkTimer < _checkInterval) return;
        _checkTimer = 0f;

        Collider2D[] items = Physics2D.OverlapCircleAll(transform.position, _attractRadius);
        foreach (var collider in items)
        {
            if (!collider.CompareTag("Item")) continue;

            WorldItem worldItem = collider.GetComponent<WorldItem>();

            if (worldItem == null) continue;

            float distance = Vector2.Distance(transform.position, worldItem.transform.position);

            if (worldItem.IsMove) continue;

            if (Time.time > worldItem.GetComponent<WorldItem>().SpawnTime + worldItem.PickupDelay)
            {
                if (_inventory.CanBeAdded(worldItem.ItemId))
                {
                    MoveItemToPlayer(worldItem);
                }
            }
        }
    }

    private void CollectItem(WorldItem worldItem)
    {
        // Проверяем, прошло ли время задержки
        if (Time.time > worldItem.GetComponent<WorldItem>().SpawnTime + worldItem.PickupDelay)
        {
            if (!_inventory.CanBeAdded(worldItem.ItemId)) return;

            int added = _inventory.AddItem(worldItem.ItemId, worldItem.Amount);
            // Пытаемся добавить предмет в инвентарь
            if (added > 0)
            {
                if (added >= worldItem.Amount)
                {
                    // Все предметы подобраны - удаляем объект
                    Destroy(worldItem.gameObject);
                    //Debug.Log($"Picked up {worldItem.ItemId} x{worldItem.Amount}");
                }
                else
                {
                    // Добавили только часть - уменьшаем количество в WorldItem
                    int remainder = worldItem.Amount - added;
                    worldItem.SetItem(worldItem.ItemId, remainder);
                    Debug.Log($"Picked up {worldItem.ItemId} x{added}, {remainder} remain on ground");
                }

                _inventoryUIManager.UpdateHotbarSlots();

                _pickupPopupService.ShowPopup(worldItem.ItemId, added);
            }
            else
            {
                // Если нет места в инвентаре, можно показать сообщение или сделать что-то еще
                Debug.Log("Inventory is full!");
            }
        }

    }

    private void MoveItemToPlayer(WorldItem item)
    {
        item.CurrentSequence.Stop();
        item.IsMove = true;

        if (item.CurrentTween.isAlive)
            item.CurrentTween.Stop();

        // Рассчитываем время на основе расстояния
        var startDistance = Vector2.Distance(item.transform.position, transform.position);
        var duration = Mathf.Max(startDistance / _attractSpeed, 0.1f); // Минимальная длительность

        // Запоминаем стартовую позицию
        Vector3 startPos = item.transform.position;
        Vector3 targetPos = transform.position;

        item.CurrentTween = Tween.Custom(
            0f, 1f, duration,
            (progress) => {
                // Применяем easing к прогрессу
                float easedProgress = Easing.Evaluate(progress, Ease.InQuad);

                // Линейная интерполяция между стартовой и ТЕКУЩЕЙ позицией игрока
                // Это решает проблему рывков
                Vector3 currentTargetPos = transform.position;

                // Интерполируем от начальной позиции к текущей позиции игрока
                // с учетом прогресса
                item.transform.position = Vector2.Lerp(
                    startPos,
                    currentTargetPos,
                    easedProgress
                );

                // Проверяем, не достигли ли мы цели
                if (Vector2.Distance(item.transform.position, transform.position) <= 0.1f)
                {
                    item.CurrentTween.Stop();
                    item.IsMove = false;
                    item.transform.position = transform.position;
                    CollectItem(item);
                }
            }
        )
        .OnComplete(() => {
            if (item.IsMove)
            {
                item.IsMove = false;
            }
        });
    }
}