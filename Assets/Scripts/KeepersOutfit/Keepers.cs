using UnityEngine;

/// <summary>
/// Процедурная анимация парения
/// </summary>
public class Keepers : MonoBehaviour
{
    /// <summary>
    /// Начальная позиция
    /// </summary>
    private Vector3 _startPosition;

    /// <summary>
    /// Время парения
    /// </summary>
    private float _time = 0f;

    /// <summary>
    /// Высота колебания
    /// </summary>
    public float Amplitude { get; set; } = 0.5f;

    /// <summary>
    /// Скорость колебания
    /// </summary>
    public float Frequency { get; set; } = 2f;        

    void Start()
    {
        // Сохраняем начальную позицию
        _startPosition = transform.position;
    }

    void Update()
    {
        // Увеличиваем время с учетом deltaTime
        _time += Time.deltaTime;

        // Вычисляем новую позицию Y используя синус
        float newY = _startPosition.y + Mathf.Sin(_time * Frequency) * Amplitude;

        // Применяем позицию
        transform.position = new Vector3(_startPosition.x, newY, _startPosition.z);
    }
}
