using UnityEngine;

public class ReachPoint : MonoBehaviour
{
    [Header("Настройки")]
    public string pointName = "Точка назначения"; // Название для отображения
    public bool oneTimeUse = true;       // Использовать только один раз

    [Header("Визуал")]
    public Color gizmoColor = Color.green;
    public float gizmoRadius = 1f;

    private bool wasReached = false;
    private CircleCollider2D circleCollider;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        // Настраиваем коллайдер
        SetupCollider();

        // Добавляем визуал
        SetupVisual();
    }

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
                Color color = distance < 14 ? new Color(0, 1, 0, 0.5f) : Color.clear;
                texture.SetPixel(x, y, color);
            }
        }
        texture.Apply();

        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
        spriteRenderer.sprite = sprite;
        spriteRenderer.sortingOrder = 10; // Поверх всего
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (oneTimeUse && wasReached) return;

        Debug.Log($"Игрок достиг точки: {pointName}");
        wasReached = true;

        // Вызываем событие
        QuestManager.Instance.OnReached?.Invoke();

        // Визуальный эффект
        ShowReachEffect();
    }

    private void ShowReachEffect()
    {
        Debug.Log($"✨ Точка {pointName} достигнута!");

        // Анимация исчезновения
        if (spriteRenderer != null)
        {
            StartCoroutine(FadeOut());
        }
    }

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

    // Визуализация в редакторе
    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireSphere(transform.position, gizmoRadius);

        // Рисуем название
#if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 2, pointName);
#endif
    }
}
