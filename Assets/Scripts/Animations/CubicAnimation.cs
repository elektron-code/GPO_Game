using UnityEngine;

public class CubicHermiteAnimation : MonoBehaviour
{
    /// <summary>
    /// Продожительность анимации
    /// </summary>
    public float duration = 2f;

    /// <summary>
    /// Коэффициент, регулирующий длину касательных векторов
    /// </summary>
    public float tangentStrength = 2f; // Управление кривизной

    private float _timer = 0f;

    /// <summary>
    /// Начальная точка
    /// </summary>
    private Vector3 _startPos;

    /// <summary>
    /// Конечгая точка
    /// </summary>
    private Vector3 _endPos;

    /// <summary>
    /// Касательныq вектор, управляющиq формой кривой
    /// </summary>
    private Vector3 _startTangent;

    /// <summary>
    /// Касательныq вектор, управляющиq формой кривой
    /// </summary>
    private Vector3 _endTangent;

    void Start()
    {
        _startPos = transform.position;
        _endPos = new Vector3(5f, 0f, 0f);

        // Задаем касательные
        _startTangent = Vector3.right * tangentStrength;
        _endTangent = Vector3.left * tangentStrength;
    }

    void Update()
    {
        _timer += Time.deltaTime;
        float t = Mathf.Clamp01(_timer / duration);

        transform.position = CubicHermite(_startPos, _endPos, _startTangent, _endTangent, t);

        if (t >= 1f)
        {
            _timer = 0f;

            Vector3 temp = _startPos;
            _startPos = _endPos;
            _endPos = temp;
        }
    }

    private Vector3 CubicHermite(Vector3 p0, Vector3 p1, Vector3 m0, Vector3 m1, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;

        float h00 = 2f * t3 - 3f * t2 + 1f;
        float h10 = t3 - 2f * t2 + t;
        float h01 = -2f * t3 + 3f * t2;
        float h11 = t3 - t2;

        return h00 * p0 + h10 * m0 + h01 * p1 + h11 * m1;
    }
}