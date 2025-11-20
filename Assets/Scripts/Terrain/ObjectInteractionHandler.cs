using UnityEngine;

/// <summary>
/// Обработчик взаимодействий с сгенерированными объектами (деревья, камни и т.д.).
/// </summary>
public static class ObjectInteractionHandler
{
    /// <summary>
    /// Уничтожает объект при взаимодействии (например, в OnTriggerEnter2D).
    /// Можно расширить: добавить звук, частицы, дроп и т.д.
    /// </summary>
    /// <param name="objectToDestroy">GameObject, помеченный как "GeneratedObject"</param>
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

        // 🔥 Здесь можно добавить:
        // - ParticleSystem (например, листья при рубке дерева)
        // - AudioSource.PlayOneShot(chopSound);
        // - Inventory.Add("wood", 1);
        // - Analytics.Event("ObjectDestroyed", objectToDestroy.name);

        Object.Destroy(objectToDestroy);
    }
}