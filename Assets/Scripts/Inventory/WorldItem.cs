using PrimeTween;
using UnityEngine;
using VContainer;

/// <summary>
/// Хранит информацию о созданном в мире предмете.
/// </summary>
public class WorldItem : MonoBehaviour
{
    [Inject] private IItemCatalog _catalog;

    /// <summary>
    /// Ссылка на SpriteRenderer для установки спрайта.
    /// </summary>
    private SpriteRenderer _spriteRenderer;

    /// <summary>
    /// Время создания предмета.
    /// </summary>
    public float SpawnTime; 

    /// <summary>
    /// Время, через которое созданный предмет можно будет подобрать.
    /// </summary>
    public float PickupDelay = 2f;

    /// <summary>
    /// Возвращает и задаёт ID предмета.
    /// </summary>
    public string ItemId { get; set; }

    /// <summary>
    /// Возвращает и задаёт количество предмета.
    /// </summary>
    public int Amount { get; set; }

    public bool IsMove { get; set; } = false;

    public Sequence CurrentSequence { get; set; }
    public Tween CurrentTween { get; set; }

    private void Awake()
    {
        SpawnTime = Time.time;
        //Поиск SpriteRenderer на том же GameObject'е
        _spriteRenderer = GetComponent<SpriteRenderer>();

        //Проверка, был ли найден SpriteRenderer
        if (_spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer not found on " + gameObject.name);
        }
    }

    private void OnDestroy()
    {
        CurrentSequence.Stop();
        CurrentTween.Stop();
    }

    /// <summary>
    /// Устанавливает информацию о предмете в префаб.
    /// </summary>
    /// <param name="itemId">Id устанавливаемого предмета.</param>
    /// <param name="amount">Количество устанавливаемого предмета.</param>
    public void SetItem(string itemId, int amount)
    {
        ItemId = itemId;
        Amount = amount;

        Item item = ItemCatalog.Instance.GetItem(itemId);

        if (item != null)
        {
            _spriteRenderer.sprite = SpriteProvider.GetSprite(item.IconPath);
        }
        else
        {
            Debug.Log("Can't Set Item.");
        }
    }
}