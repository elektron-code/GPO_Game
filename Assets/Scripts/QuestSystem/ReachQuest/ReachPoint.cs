using UnityEngine;

/// <summary>
/// Описывает точку, которую необходимо достичь по квесту.
/// </summary>
public class ReachPoint : MonoBehaviour
{
    /// <summary>
    /// Флаг, определяющий достигнута ли точка.
    /// </summary>
    private bool _wasReached = false;

    /// <summary>
    /// Флаг для использования один раз.
    /// </summary>
    private bool _oneTimeUse = true;

    /// <summary>
    /// Коллайдер.
    /// </summary>
    private CircleCollider2D _circleCollider;

    /// <summary>
    /// Рендер спрайта.
    /// </summary>
    private SpriteRenderer _spriteRenderer;

    /// <summary>
    /// Цвет точки в игре.
    /// </summary>
    [SerializeField]
    private Color _visualColor = Color.red;

    /// <summary>
    /// Радиус точки.
    /// </summary>
    [SerializeField]
    private float _gizmoRadius = 1f;

    /// <summary>
    /// Название точки.
    /// </summary>
    public string PointName = "Точка назначения";

    void Start()
    {
        // Настраиваем коллайдер
        SetupCollider();

        // Добавляем визуал
        SetupVisual();
    }

    /// <summary>
    /// Настраивает коллайдер.
    /// </summary>
    private void SetupCollider()
    {
        // Добавляем CircleCollider2D если его нет
        _circleCollider = GetComponent<CircleCollider2D>();
        if (_circleCollider == null)
        {
            _circleCollider = gameObject.AddComponent<CircleCollider2D>();
        }

        _circleCollider.isTrigger = true;
        _circleCollider.radius = 1f; // Радиус срабатывания
    }

    /// <summary>
    /// Настраивает визуал точки.
    /// </summary>
    private void SetupVisual()
    {
        // Добавляем SpriteRenderer если его нет
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer == null)
        {
            _spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        // Создаем простой круглый спрайт
        Texture2D texture = new Texture2D(32, 32);
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(16, 16));
                Color color = distance < 14 ? _visualColor : Color.clear;
                //color.a = 1f;
                texture.SetPixel(x, y, color);
            }
        }
        texture.Apply();

        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
        _spriteRenderer.sprite = sprite;
        _spriteRenderer.color = Color.red;
        _spriteRenderer.sortingOrder = 10; // Поверх всего

    }

    /// <summary>
    /// Обрабатывает событий пересечения игрока с точкой.
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (_oneTimeUse && _wasReached) return;

        Debug.Log($"Игрок достиг точки: {PointName}");
        _wasReached = true;

        // Вызываем событие
        QuestManager.OnReached?.Invoke(this);

        // Визуальный эффект
        ShowReachEffect();
    }

    /// <summary>
    /// Добавляет визуальные эффекты для точки.
    /// </summary>
    private void ShowReachEffect()
    {
        Debug.Log($"✨ Точка {PointName} достигнута!");

        // Анимация исчезновения
        if (_spriteRenderer != null)
        {
            StartCoroutine(FadeOut());
        }
    }

    /// <summary>
    /// Описывает логику исчезновения точки.
    /// </summary>
    /// <returns></returns>
    private System.Collections.IEnumerator FadeOut()
    {
        float duration = 1f;
        float elapsed = 0;
        Color startColor = _spriteRenderer.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1, 0, elapsed / duration);
            _spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        // Уничтожаем объект
        Destroy(gameObject);
    }
}
