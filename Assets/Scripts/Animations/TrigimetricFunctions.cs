using UnityEngine;

/// <summary>
/// Анимации через тригометрические функции
/// </summary>
public class TrigimetricFunctions : MonoBehaviour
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

    private float _direction = 1f;

    void Start()
    {
        // Сохраняем начальную позицию
        _startPosition = transform.position;
    }

    void Update()
    {
        //SinAnimation();
        //CosAnimation();
        //TanAnimation();
        //СonAnimation();
        //ASinAnimation();
        //ACosAnimation();
        //AtanAnimation();
        ACotAnimation();
    }

    private void SinAnimation()
    {
        // Увеличиваем время с учетом deltaTime
        _time += Time.deltaTime * Frequency;

        // Вычисляем новую позицию Y используя синус
        float newY = _startPosition.y + Mathf.Sin(_time) * Amplitude;

        // Применяем позицию
        transform.position = new Vector3(_startPosition.x, newY, _startPosition.z);
    }

    private void CosAnimation()
    {
        // Увеличиваем время с учетом deltaTime
        _time += Time.deltaTime * Frequency;

        // Вычисляем новую позицию Y используя синус
        float newY = _startPosition.y + Mathf.Cos(_time) * Amplitude;

        // Применяем позицию
        transform.position = new Vector3(_startPosition.x, newY, _startPosition.z);
    }

    private void TanAnimation()
    {
        ////замедление в начале после чего ускорается и замедляется
        //_time += Time.deltaTime * Frequency;
        //float newX = _startPosition.x + Mathf.Tan(_time);
        //transform.position = new Vector3(newX, _startPosition.y, _startPosition.z);

        _time += Time.deltaTime * Frequency;

        // Используем синус для возвратного движения, но "сплющиваем" его тангенсом
        // Это создаст эффект замедления в крайних точках
        float t = Mathf.Sin(_time);

        // Применяем нелинейное преобразование к синусу
        // Значение будет плавно нарастать, быстро проходить середину и замедляться в конце
        float easedT = Mathf.Tan(t * 0.8f) / Mathf.Tan(0.8f); // Нормализуем, чтобы диапазон был [-1, 1]
        //Похож на эффект волны

        float newX = _startPosition.x + easedT * Amplitude;
        transform.position = new Vector3(newX, _startPosition.y, _startPosition.z);
    }

    private void СonAnimation()
    {
        //_time += Time.deltaTime * Frequency;
        //float t = Mathf.Cos(_time);
        //float cotTanT = 1 / Mathf.Tan(t * 0.8f);
        //float cotTan = 1 / Mathf.Tan(0.8f);
        //float easedT = cotTanT / cotTan;
        //float newX = _startPosition.x + easedT * Amplitude;
        //transform.position = new Vector3(newX, _startPosition.y, _startPosition.z);

        _time += Time.deltaTime * Frequency;

        // Используем синус
        float t = Mathf.Sin(_time);

        // Создаём эффект "котангенса" через параболу
        // Это даст такой же визуальный эффект, но без математических скачков
        float easedT = t * t * Mathf.Sign(t); // -1..1 с плавными границами

        // Регулируем "крутизну" как у котангенса
        easedT = Mathf.Pow(Mathf.Abs(easedT), 0.8f) * Mathf.Sign(easedT);

        float newX = _startPosition.x + easedT * Amplitude;
        transform.position = new Vector3(newX, _startPosition.y, _startPosition.z);

    }

    private void ASinAnimation()
    {
        // Увеличиваем время
        _time += Time.deltaTime * Frequency * _direction;

        // Если дошли до конца диапазона [-1, 1], меняем направление
        if (Mathf.Abs(_time) >= 1f)
        {
            // Ограничиваем точно 1 или -1
            _time = Mathf.Sign(_time) * 1f;
            // Меняем направление
            _direction *= -1f; 
        }

        // Вычисляем позицию по арксинусу
        float newY = _startPosition.y + Mathf.Asin(_time) * Amplitude;

        transform.position = new Vector3(_startPosition.x, newY, _startPosition.z);
    }

    private void ACosAnimation()
    {
        // Увеличиваем время
        _time += Time.deltaTime * Frequency * _direction;

        // Если дошли до конца диапазона [-1, 1], меняем направление
        if (Mathf.Abs(_time) >= 1f)
        {
            // Ограничиваем точно 1 или -1
            _time = Mathf.Sign(_time) * 1f;
            // Меняем направление
            _direction *= -1f; 
        }

        // Вычисляем позицию по арксинусу
        float newY = _startPosition.y + Mathf.Acos(_time) * Amplitude;

        transform.position = new Vector3(_startPosition.x, newY, _startPosition.z);
    }

    private void AtanAnimation()
    {
        _time += Time.deltaTime * Frequency;

        // Создаем цикличный входной сигнал
        float t = Mathf.Sin(_time);

        float atanValue = Mathf.Atan(t * 3f);

        // Нормализуем к диапазону [-1, 1]
        float normalized = atanValue / (Mathf.PI / 2f);

        float newX = _startPosition.x + normalized * Amplitude;
        transform.position = new Vector3(newX, _startPosition.y, _startPosition.z);
    }

    private void ACotAnimation()
    {
        _time += Time.deltaTime * Frequency;

        // Создаем цикличный входной сигнал
        float t = Mathf.Sin(_time);

        // Вычисляем арккотангенс
        float acotValue = (Mathf.PI / 2f) - Mathf.Atan(t * 3f);

        // Нормализуем к диапазону [-1, 1]
        // Сдвигаем так, чтобы при t = -1 было -1, при t = 1 было 1
        float normalized = (acotValue - (Mathf.PI / 2f)) / (Mathf.PI / 2f);

        float newX = _startPosition.x + normalized * Amplitude;
        transform.position = new Vector3(newX, _startPosition.y, _startPosition.z);
    }    
}

// Arccot = π/2 - Atan(t)
// При t = -∞: Arccot = π
// При t = 0:  Arccot = π/2
// При t = +∞: Arccot = 0
