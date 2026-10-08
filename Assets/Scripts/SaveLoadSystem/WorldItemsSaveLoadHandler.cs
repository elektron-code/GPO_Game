using UnityEngine;
using VContainer;
using VContainer.Unity;
using System.Collections.Generic;

/// <summary>
/// Обрабатывает сохранение/загрузку предметов в мире.
/// </summary>
public class WorldItemsSaveLoadHandler : MonoBehaviour, ISaveable
{
    /// <summary>
    /// Ссылка на сервис с методами сохранения и загрузки данных.
    /// </summary>
    [Inject] private ISaveLoadService _saveLoadService;
    [Inject] private IObjectResolver _container;

    [SerializeField] private GameObject _worldItemPrefab;

    private void Start()
    {
        _saveLoadService.Register(this);
    }

    private void OnDestroy()
    {
        _saveLoadService.Unregister(this);
    }

    /// <summary>
    /// Реализует метод сохранения интерфейса ISaveable.
    /// </summary>
    /// <param name="data"></param>
    public void SaveData(GameData data)
    {
        data.DroppedItems.Clear();

        // Находим все объекты WorldItem на сцене
        WorldItem[] allDroppedItems = FindObjectsOfType<WorldItem>();

        foreach (var item in allDroppedItems)
        {
            WorldItemSaveData itemData = new WorldItemSaveData
            {
                ItemId = item.ItemId,
                Amount = item.Amount,
                Position = new float[] {
                    item.transform.position.x,
                    item.transform.position.y,
                    item.transform.position.z
                    }
            };

            data.DroppedItems.Add(itemData);
        }
    }

    /// <summary>
    /// Реализует метод загрузки интерфейса ISaveable.
    /// </summary>
    /// <param name="data"></param>
    public void LoadData(GameData data)
    {
        // Очищаем сцену от текущих предметов
        WorldItem[] currentItems = FindObjectsOfType<WorldItem>();

        if (currentItems != null)
        {
            foreach (var item in currentItems)
            {
                Destroy(item.gameObject);
            }
        }

        // Спавним предметы из файла сохранения
        foreach (var itemData in data.DroppedItems)
        {
            Vector3 spawnPosition = new Vector3(
                itemData.Position[0],
                itemData.Position[1],
                itemData.Position[2]
            );

            // Создаем предмет через DI контейнер
            GameObject droppedItemGO = _container.Instantiate(_worldItemPrefab, spawnPosition, Quaternion.identity);

            WorldItem worldItem = droppedItemGO.GetComponent<WorldItem>();
            if (worldItem != null)
            {
                // Устанавливаем ID, количество и обновляем спрайт
                worldItem.SetItem(itemData.ItemId, itemData.Amount);
            }

            // Останавливаем предмет при загрузке и фиксируем Z на 0
            Rigidbody2D rb = droppedItemGO.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Обнуляем скорость
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;

                // Принудительно убираем Z-смещение, если оно накопилось
                droppedItemGO.transform.position = new Vector3(itemData.Position[0], itemData.Position[1], 0f);
            }
        }
    }
}
