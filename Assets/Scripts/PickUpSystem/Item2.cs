using Inventory.Model;
using System.Collections;
using UnityEngine;

/// <summary>
/// Предмет инвентаря.
/// </summary>
public class Item2 : MonoBehaviour
{
    /// <summary>
    /// Источник аудио для звука подбирания предмета.
    /// </summary>
    [SerializeField]
    private AudioSource _audioSource;

    /// <summary>
    /// Длительность анимации поднятия предмета.
    /// </summary>
    [SerializeField]
    private float _duration = 0.3f;

    /// <summary>
    /// Возвращает и задает предмет инвентаря.
    /// </summary>
    [field: SerializeField]
    public ItemSO InventoryItem { get; private set; }

    /// <summary>
    /// Возвращает и задает количестов предметов.
    /// </summary>
    [field: SerializeField]
    public int Quantity { get; set; } = 1;

    private void Start()
    {
        GetComponent<SpriteRenderer>().sprite = InventoryItem.ItemImage;
    }

    /// <summary>
    /// Уничтожает предмет.
    /// </summary>
    public void DestroyItem()
    {
        GetComponent<Collider2D>().enabled = false;
        StartCoroutine(AnimateItemPickUp());
    }

    /// <summary>
    /// Запускает анимацию поднятия предмета игроком.
    /// </summary>
    /// <returns></returns>
    private IEnumerator AnimateItemPickUp()
    {
        _audioSource.Play();
        Vector3 startScale = transform.localScale;
        Vector3 endScale = Vector3.zero;
        float currentTime = 0;
        while (currentTime < _duration)
        {
            currentTime += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, endScale, currentTime / _duration);
            yield return null;
        }
        Destroy(gameObject);
    }
}
