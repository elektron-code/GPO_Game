using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    [Header("Настройки движения")]
    [Tooltip("Амплитуда колебаний в пикселях (локальных единицах)")]
    [SerializeField] private float amplitude = 20f;

    [Tooltip("Скорость колебаний (чем больше, тем быстрее)")]
    [SerializeField] private float speed = 1.5f;

    [Tooltip("Случайная начальная фаза для разнообразия")]
    [SerializeField] private bool randomStartPhase = true;

    [Header("Дополнительно")]
    [Tooltip("Вращать объект при парении? (только по оси Z)")]
    [SerializeField] private bool rotateWhileFloating = false;
    [Tooltip("Максимальный угол поворота (в градусах)")]
    [SerializeField] private float maxRotationAngle = 5f;

    private RectTransform rectTransform;
    private Vector2 originalPosition;
    private float phaseOffset;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            Debug.LogError("FloatingUI: скрипт должен быть на объекте с RectTransform (UI-элемент)");
            enabled = false;
            return;
        }

        originalPosition = rectTransform.anchoredPosition;

        if (randomStartPhase)
            phaseOffset = Random.Range(0f, Mathf.PI * 2f);
        else
            phaseOffset = 0f;
    }

    private void Update()
    {
        if (rectTransform == null) return;

        float verticalOffset = Mathf.Sin((Time.time * speed) + phaseOffset) * amplitude;

        rectTransform.anchoredPosition = new Vector2(originalPosition.x, originalPosition.y + verticalOffset);

        if (rotateWhileFloating)
        {
            float rotationZ = Mathf.Sin((Time.time * speed) + phaseOffset) * maxRotationAngle;
            rectTransform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
        }
    }

    public void SetParameters(float newAmplitude, float newSpeed)
    {
        amplitude = newAmplitude;
        speed = newSpeed;
    }
}
