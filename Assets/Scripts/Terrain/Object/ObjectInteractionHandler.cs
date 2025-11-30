using UnityEngine;

/// <summary>
/// Обработчик взаимодействий с сгенерированными объектами (деревья, камни и т.д.).
/// </summary>
public static class ObjectInteractionHandler
{
    // Статическая ссылка на префаб предмета (назначьте в инспекторе через другой скрипт)
    public static GameObject ItemPrefab { get; set; }

    /// <summary>
    /// Уничтожает объект и выбрасывает предмет в мир.
    /// </summary>
    public static void DestroyInteractableObject(GameObject objectToDestroy)
    {
        if (objectToDestroy == null)
        {
            Debug.LogWarning("Попытка уничтожить null объект.");
            return;
        }

        if (!objectToDestroy.CompareTag("GeneratedObject"))
        {
            Debug.LogWarning($"Объект {objectToDestroy.name} не помечен как 'GeneratedObject'. Уничтожение отменено.");
            return;
        }

        ResourceDataHolder holder = objectToDestroy.GetComponent<ResourceDataHolder>();
        if (holder == null)
        {
            Debug.LogError($"У объекта {objectToDestroy.name} отсутствует компонент ResourceDataHolder!");
            Object.Destroy(objectToDestroy);
            return;
        }

        string resourceId = holder.resourceId;
        Transform playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (playerTransform != null)
        {
            if (ItemPrefab != null)
            {
                Vector3 dropOffset = playerTransform.right * 0.8f + Vector3.up * 0.5f;
                Vector3 dropPosition = playerTransform.position + dropOffset;

                GameObject droppedItemGO = Object.Instantiate(ItemPrefab, dropPosition, Quaternion.identity);
                WorldItem worldItem = droppedItemGO.GetComponent<WorldItem>();

                if (worldItem != null)
                {
                    worldItem.SetItem(resourceId, Random.Range(1, 3));
                    Rigidbody2D rb = droppedItemGO.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        Vector3 throwDirection = (playerTransform.forward + Vector3.right * 0.5f).normalized;
                        rb.AddForce(throwDirection * 5f, ForceMode2D.Impulse);
                    }
                }
                else
                {
                    Debug.LogError("WorldItem не найден на ItemPrefab!");
                    Object.Destroy(droppedItemGO);
                }
            }
            else
            {
                Debug.LogError("ItemPrefab не назначен в ObjectInteractionHandler!");
            }
        }
        Object.Destroy(objectToDestroy);
    }
}