using System.Collections;
using UnityEngine;

public class UIToObjectRotator : MonoBehaviour
{
    [Tooltip("Canvas, на котором находятся объекты (найдётся автоматически, если не указан)")]
    [SerializeField] private Canvas parentCanvas;

    [SerializeField]  private RectTransform rectTransform;
    [SerializeField]  private float duration = 0.2f;
    private Camera uiCamera;

    private void Awake()
    {
        if (rectTransform == null)
        {
            Debug.LogError("UIRotatorToTarget: у объекта нет RectTransform!");
            enabled = false;
            return;
        }

        if (parentCanvas == null)
            parentCanvas = GetComponentInParent<Canvas>();

        if (parentCanvas == null)
        {
            Debug.LogError("UIRotatorToTarget: объект не находится внутри Canvas!");
            enabled = false;
            return;
        }

        if (parentCanvas.renderMode == RenderMode.ScreenSpaceCamera)
            uiCamera = parentCanvas.worldCamera;
        else if (parentCanvas.renderMode == RenderMode.WorldSpace)
            uiCamera = Camera.main;
    }

    public void PointToTarget(RectTransform target)
    {
        if (rectTransform == null || target == null) return;

        Vector2 fromScreenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, rectTransform.position);
        Vector2 toScreenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, target.position);

        Vector2 direction = toScreenPos - fromScreenPos;
        if (direction == Vector2.zero) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        angle -= 90f;

        rectTransform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public void PointToTargetSmooth(RectTransform target)
    {
        StartCoroutine(SmoothRotate(target, duration));
    }

    private IEnumerator SmoothRotate(RectTransform target, float duration)
    {
        if (target == null) yield break;

        Quaternion startRot = rectTransform.rotation;

        Vector2 fromScreenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, rectTransform.position);
        Vector2 toScreenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, target.position);
        Vector2 direction = toScreenPos - fromScreenPos;

        if (direction == Vector2.zero) yield break;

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
