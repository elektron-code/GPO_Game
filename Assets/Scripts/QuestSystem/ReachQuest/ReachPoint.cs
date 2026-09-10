using UnityEngine;

/// <summary>
/// Описывает точку, которую необходимо достичь по квесту.
/// </summary>
public class ReachPoint : MonoBehaviour
{
    /// <summary>
    /// Флаг, определяющий достигнута ли точка.
    /// </summary>
    private bool wasReached = false;

    private CircleCollider2D circleCollider;
    private SpriteRenderer spriteRenderer;

    [Header("Настройки")]
    /// <summary>
    /// Название точки.
    /// </summary>
    public string pointName = "Точка назначения";

    /// <summary>
    /// Флаг для использования один раз.
    /// </summary>
    public bool oneTimeUse = true;

    [Header("Визуал")]
    /// <summary>
    /// Цвет точки в игре.
    /// </summary>
    public Color visualColor = Color.red;

    /// <summary>
    /// Радиус точки.
    /// </summary>
    public float gizmoRadius = 1f;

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
        circleCollider = GetComponent<CircleCollider2D>();
        if (circleCollider == null)
        {
            circleCollider = gameObject.AddComponent<CircleCollider2D>();
        }

        circleCollider.isTrigger = true;
        circleCollider.radius = 1f; // Радиус срабатывания
    }

    /// <summary>
    /// Настраивает визуал точки.
    /// </summary>
    private void SetupVisual()
    {
        // Добавляем SpriteRenderer если его нет
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        // Создаем простой круглый спрайт
        Texture2D texture = new Texture2D(32, 32);
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(16, 16));
                Color color = distance < 14 ? visualColor : Color.clear;
                //color.a = 1f;
                texture.SetPixel(x, y, color);
            }
        }
        texture.Apply();

        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
        spriteRenderer.sprite = sprite;
        spriteRenderer.color = Color.red;
        spriteRenderer.sortingOrder = 10; // Поверх всего

    }

    /// <summary>
    /// Обрабатывает событий пересечения игрока с точкой.
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (oneTimeUse && wasReached) return;

        Debug.Log($"Игрок достиг точки: {pointName}");
        wasReached = true;

        // Вызываем событие
        QuestManager.OnReached?.Invoke();

        // Визуальный эффект
        ShowReachEffect();
    }

    /// <summary>
    /// Добавляет визуальные эффекты для точки.
    /// </summary>
    private void ShowReachEffect()
    {
        Debug.Log($"✨ Точка {pointName} достигнута!");

        // Анимация исчезновения
        if (spriteRenderer != null)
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
        Color startColor = spriteRenderer.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1, 0, elapsed / duration);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        // Уничтожаем объект
        Destroy(gameObject);
    }
}
