using UnityEngine;

/// <summary>
/// Хранит информацию о созданном в мире предмете.
/// </summary>
public class WorldItem : MonoBehaviour
{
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
    public float PickupDelay = 1f;

    /// <summary>
    /// Возвращает и задаёт ID предмета.
    /// </summary>
    public string ItemId { get; set; }

    /// <summary>
    /// Возвращает и задаёт количество предмета.
    /// </summary>
    public int Amount { get; set; }

    private void Awake()
    {
        //Поиск SpriteRenderer на том же GameObject'е
        _spriteRenderer = GetComponent<SpriteRenderer>();

        //Проверка, был ли найден SpriteRenderer
        if (_spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer not found on " + gameObject.name);
        }
    }

    private void Start()
    {
        SpawnTime = Time.time; 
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

        Item item = ItemController.Instance.GetItem(itemId);

        if (item != null)
        {
            _spriteRenderer.sprite = Resources.Load<Sprite>(item.IconPath);
            Debug.Log("Set Item.");
        }
        else
        {
            Debug.Log("Can't Set Item.");
        }

    }
}