using Inventory.UI;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Система для отображения предмета во время его перетаскивания.
/// </summary>
public class MouseFollower : MonoBehaviour
{
    /// <summary>
    /// Холст, на ктором находится интерфейс инвентаря.
    /// </summary>
    [SerializeField]
    private Canvas _canvas;

    /// <summary>
    /// Камера.
    /// </summary>
    [SerializeField]
    private Camera _mainCamera;

    /// <summary>
    /// Предмет инвентаря.
    /// </summary>
    [SerializeField]
    private InventoryItem _item;

    public void Awake()
    {
        _canvas = transform.root.GetComponent<Canvas>();
        _mainCamera = Camera.main;
        _item = GetComponentInChildren<InventoryItem>();
    }

    /// <summary>
    /// Устанавливает данные для предмета.
    /// </summary>
    /// <param name="sprite"></param>
    /// <param name="quantity"></param>
    public void SetData(Sprite sprite, int quantity)
    {
        _item.SetData(sprite, quantity);

    }

    /// <summary>
    /// Обновляет перемещение предмета вслед за мышью.
    /// </summary>
    public void Update()
    {
        Vector2 position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)_canvas.transform,
            Input.mousePosition,
            _canvas.worldCamera,
            out position);
        transform.position = _canvas.transform.TransformPoint(position);
    }

    /// <summary>
    /// Переключает активность предмета.
    /// </summary>
    /// <param name="var">Булевое значение. Если true, предмет включен.
    /// Если false, предмет выключен.</param>
    public void Toggle(bool var)
    {
        Debug.Log($"Item toggled {var}");
        gameObject.SetActive(var);
    }
}
