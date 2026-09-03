using UnityEngine;

public class Linear : MonoBehaviour
{
    /// <summary>
    /// Конечная точка интерполяции.
    /// </summary>
    public Vector3 _targetPosition = new Vector3(5f, 0f, 0f);

    /// <summary>
    /// Начальная точка интерполяции.
    /// </summary>
    private Vector3 _startPosition;

    /// <summary>
    /// Длительность движения (в секундах).
    /// </summary>
    public float _duration = 2f;

    /// <summary>
    /// Таймер для отслеживания времени.
    /// </summary>
    private float _timer = 0f;

    /// <summary>
    /// Направление движения: 1 - вперед, -1 - назад.
    /// </summary>
    private int _direction = 1;

    void Start()
    {
        _startPosition = transform.position;
    }

    void Update()
    {
        // Обновляем таймер с учетом направления
        _timer += Time.deltaTime * _direction;

        // Проверяем достижение границ
        if (_timer >= _duration)
        {
            _timer = _duration;
            _direction = -1; 
        }
        else if (_timer <= 0)
        {
            _timer = 0;
            _direction = 1; 
        }

        // Нормированный параметр интерполяции [0, 1]
        float t = _timer / _duration;

        // Линейная интерполяция: result = from + (to - from) * t
        Vector3 from = _startPosition;
        Vector3 to = _targetPosition;

        float x = from.x + (to.x - from.x) * t;
        float y = from.y + (to.y - from.y) * t;
        float z = from.z + (to.z - from.z) * t;

        transform.position = new Vector3(x, y, z);

        // Альтернативная однострочная запись:
        // transform.position = from + (to - from) * t;
    }
}



// Двигаем к точке (5,0,0)
//transform.position = Vector3.Lerp(transform.position, targetPosition, speed * Time.deltaTime);

// Ручная реализация Lerp:
//public Vector3 targetPosition = new Vector3(5f, 0f, 0f); // Точка назначения
//public float speed = 2f;

// Или в одну строку:
// transform.position = from + (to - from) * t;