using UnityEngine;
using UnityEngine.UI;

public class MouseFollower : MonoBehaviour
{
    [SerializeField]
    private Canvas _canvas;

    [SerializeField]
    private Camera _mainCamera;

    [SerializeField]
    private InventoryItem _item;

    public void Awake()
    {
        _canvas = transform.root.GetComponent<Canvas>();
        _mainCamera = Camera.main;
        _item = GetComponentInChildren<InventoryItem>();
    }

    public void SetData(Sprite sprite, int quantity)
    {
        _item.SetData(sprite, quantity);

    }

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

    public void Toggle(bool var)
    {
        Debug.Log($"Item toggled {var}");
        gameObject.SetActive(var);
    }
}
