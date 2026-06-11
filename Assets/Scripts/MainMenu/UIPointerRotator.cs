using UnityEngine;

public class UIPointerRotator : MonoBehaviour
{
    [Tooltip("Родительский Canvas (если не указан, будет найден автоматически)")]
    [SerializeField] private Canvas parentCanvas;

    [SerializeField]  private RectTransform rectTransform;
    private Camera uiCamera;

    private void Awake()
    {
        if (rectTransform == null)
        {
            Debug.LogError("UIPointerRotator: компонент RectTransform отсутствует!");
            enabled = false;
            return;
        }

        if (parentCanvas == null)
            parentCanvas = GetComponentInParent<Canvas>();

        if (parentCanvas == null)
        {
            Debug.LogError("UIPointerRotator: объект не находится внутри Canvas!");
            enabled = false;
            return;
        }

        if (parentCanvas.renderMode == RenderMode.ScreenSpaceCamera)
            uiCamera = parentCanvas.worldCamera;
        else if (parentCanvas.renderMode == RenderMode.WorldSpace)
            uiCamera = Camera.main;
    }

    public void PointToCursor()
    {
        if (rectTransform == null) return;

        Vector2 objectScreenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, rectTransform.position);
        Vector2 cursorScreenPos = Input.mousePosition;

        Vector2 direction = cursorScreenPos - objectScreenPos;

        if (direction == Vector2.zero) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        angle -= 90f;

        rectTransform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public void PointToCursorSmooth(float duration = 0.2f)
    {
        StartCoroutine(SmoothRotate(duration));
    }

    private System.Collections.IEnumerator SmoothRotate(float duration)
    {
        Quaternion startRot = rectTransform.rotation;

        Vector2 objectScreenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, rectTransform.position);
        Vector2 cursorScreenPos = Input.mousePosition;
        Vector2 direction = cursorScreenPos - objectScreenPos;
        if (direction != Vector2.zero)
        {
            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            Quaternion targetRot = Quaternion.Euler(0, 0, targetAngle);

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                rectTransform.rotation = Quaternion.Lerp(startRot, targetRot, t);
                yield return null;
            }
            rectTransform.rotation = targetRot;
        }
    }
}
