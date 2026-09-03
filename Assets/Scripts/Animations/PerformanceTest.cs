using System.Diagnostics;
using UnityEngine;

public class PerformanceTest : MonoBehaviour
{
    // Параметры для тестирования
    private int _iterations = 1000000;
    private int _warmupIterations = 100;

    // Тестовые объекты
    private Linear _linearScript;
    private CubicHermiteAnimation _hermiteScript;
    private TrigimetricFunctions _trigScript;

    // Объекты для тестирования FPS
    public GameObject _testPrefab;
    public int _objectCount = 100;
    private GameObject[] _testObjects;

    // Счетчик FPS
    private float _fpsUpdateInterval = 0.5f;
    private float _fpsAccumulator = 0;
    private int _fpsFrames = 0;
    private float _fpsTimeLeft;
    private float _currentFps;

    void Start()
    {
        _fpsTimeLeft = _fpsUpdateInterval;

        // Запуск тестов производительности
        //RunPerformanceTests();

        // Создание объектов для тестирования FPS
        CreateTestObjects();
    }

    void Update()
    {
        //Измерение FPS
        _fpsTimeLeft -= Time.deltaTime;
        _fpsAccumulator += 1f / Time.deltaTime;
        _fpsFrames++;

        if (_fpsTimeLeft <= 0)
        {
            _currentFps = _fpsAccumulator / _fpsFrames;
            UnityEngine.Debug.Log($"Текущий FPS: {_currentFps:F1}");

            _fpsTimeLeft = _fpsUpdateInterval;
            _fpsAccumulator = 0;
            _fpsFrames = 0;
        }
    }

    /// <summary>
    /// Запуск всех тестов производительности
    /// </summary>
    [ContextMenu("Run All Performance Tests")]
    void RunPerformanceTests()
    {
        UnityEngine.Debug.Log("=== ЗАПУСК ТЕСТОВ ПРОИЗВОДИТЕЛЬНОСТИ ===\n");

        TestLinearInterpolation();
        TestHermiteInterpolation();
        TestTrigonometricFunctions();

        UnityEngine.Debug.Log("\n=== ТЕСТЫ ЗАВЕРШЕНЫ ===");
    }

    /// <summary>
    /// Тест линейной интерполяции
    /// </summary>
    [ContextMenu("Test Linear Interpolation")]
    void TestLinearInterpolation()
    {
        UnityEngine.Debug.Log("--- ТЕСТ ЛИНЕЙНОЙ ИНТЕРПОЛЯЦИИ ---");

        Stopwatch sw = new Stopwatch();

        Vector3 start = Vector3.zero;
        Vector3 end = new Vector3(5f, 0f, 0f);
        float tParam = 0.02f; // Фиксированный параметр как в вашем коде

        // Прогрев (исключение влияния JIT-компиляции)
        for (int i = 0; i < _warmupIterations; i++)
        {
            float t = i / (float)_warmupIterations;
            // Ваша реализация линейной интерполяции
            float x = start.x + (end.x - start.x) * t;
            float y = start.y + (end.y - start.y) * t;
            float z = start.z + (end.z - start.z) * t;
            Vector3 result = new Vector3(x, y, z);
        }

        // Измерение производительности
        sw.Start();
        for (int i = 0; i < _iterations; i++)
        {
            float t = i / (float)_iterations;

            // Полная реализация как в вашем классе Linear
            Vector3 from = start;
            Vector3 to = end;

            float x = from.x + (to.x - from.x) * t;
            float y = from.y + (to.y - from.y) * t;
            float z = from.z + (to.z - from.z) * t;

            Vector3 result = new Vector3(x, y, z);

            // Альтернативная однострочная реализация (закомментирована)
            // Vector3 result2 = from + (to - from) * t;
        }
        sw.Stop();

        UnityEngine.Debug.Log($"Линейная интерполяция ({_iterations} вызовов): {sw.Elapsed.TotalMilliseconds:F3} мс");
        UnityEngine.Debug.Log($"Операций на вызов: 3 вычитания, 3 умножения, 3 сложения\n");
    }

    /// <summary>
    /// Тест сплайна Эрмита
    /// </summary>
    [ContextMenu("Test Hermite Interpolation")]
    void TestHermiteInterpolation()
    {
        UnityEngine.Debug.Log("--- ТЕСТ СПЛАЙНА ЭРМИТА ---");

        Stopwatch sw = new Stopwatch();

        Vector3 p0 = Vector3.zero;
        Vector3 p1 = new Vector3(5f, 0f, 0f);
        Vector3 m0 = Vector3.right * 2f;
        Vector3 m1 = Vector3.left * 2f;

        // Прогрев
        for (int i = 0; i < _warmupIterations; i++)
        {
            float t = i / (float)_warmupIterations;

            // Полная реализация как в вашем классе CubicHermiteAnimation
            float t2 = t * t;
            float t3 = t2 * t;

            float h00 = 2f * t3 - 3f * t2 + 1f;
            float h10 = t3 - 2f * t2 + t;
            float h01 = -2f * t3 + 3f * t2;
            float h11 = t3 - t2;

            Vector3 result = h00 * p0 + h10 * m0 + h01 * p1 + h11 * m1;
        }

        // Измерение
        sw.Start();
        for (int i = 0; i < _iterations; i++)
        {
            float t = i / (float)_iterations;

            // Точная копия вашего метода CubicHermite
            float t2 = t * t;
            float t3 = t2 * t;

            float h00 = 2f * t3 - 3f * t2 + 1f;
            float h10 = t3 - 2f * t2 + t;
            float h01 = -2f * t3 + 3f * t2;
            float h11 = t3 - t2;

            Vector3 result = h00 * p0 + h10 * m0 + h01 * p1 + h11 * m1;
        }
        sw.Stop();

        UnityEngine.Debug.Log($"Сплайн Эрмита ({_iterations} вызовов): {sw.Elapsed.TotalMilliseconds:F3} мс");
        UnityEngine.Debug.Log($"Операций на вызов: ~10 умножений, ~6 сложений/вычитаний\n");
    }

    /// <summary>
    /// Тест всех тригонометрических функций
    /// </summary>
    [ContextMenu("Test Trigonometric Functions")]
    void TestTrigonometricFunctions()
    {
        UnityEngine.Debug.Log("--- ТЕСТ ТРИГОНОМЕТРИЧЕСКИХ ФУНКЦИЙ ---");

        TestSinFunction();
        TestCosFunction();
        TestTanFunction();
        TestCotFunction();
        TestASinFunction();
        TestACosFunction();
        TestATanFunction();
        TestACotFunction();
    }

    void TestSinFunction()
    {
        Stopwatch sw = new Stopwatch();

        Vector3 start = Vector3.zero;
        float amplitude = 0.5f;
        float frequency = 2f;

        // Прогрев
        for (int i = 0; i < _warmupIterations; i++)
        {
            float time = i / (float)_warmupIterations;
            float sin = Mathf.Sin(time * frequency);
            float newY = start.y + sin * amplitude;
        }

        // Измерение
        sw.Start();
        for (int i = 0; i < _iterations; i++)
        {
            float time = i / (float)_iterations;

            // Реализация как в вашем методе SinAnimation
            float sin = Mathf.Sin(time * frequency);
            float newY = start.y + sin * amplitude;

            Vector3 newPosition = new Vector3(start.x, newY, start.z);
        }
        sw.Stop();

        UnityEngine.Debug.Log($"Sin-функция ({_iterations} вызовов): {sw.Elapsed.TotalMilliseconds:F3} мс");
    }

    void TestCosFunction()
    {
        Stopwatch sw = new Stopwatch();

        Vector3 start = Vector3.zero;
        float amplitude = 0.5f;
        float frequency = 2f;

        // Прогрев
        for (int i = 0; i < _warmupIterations; i++)
        {
            float time = i / (float)_warmupIterations;
            float cos = Mathf.Cos(time * frequency);
            float newY = start.y + cos * amplitude;
        }

        // Измерение
        sw.Start();
        for (int i = 0; i < _iterations; i++)
        {
            float time = i / (float)_iterations;

            // Реализация как в вашем методе CosAnimation
            float cos = Mathf.Cos(time * frequency);
            float newY = start.y + cos * amplitude;

            Vector3 newPosition = new Vector3(start.x, newY, start.z);
        }
        sw.Stop();

        UnityEngine.Debug.Log($"Cos-функция ({_iterations} вызовов): {sw.Elapsed.TotalMilliseconds:F3} мс");
    }

    void TestTanFunction()
    {
        Stopwatch sw = new Stopwatch();

        Vector3 start = Vector3.zero;
        float amplitude = 0.5f;

        // Прогрев
        for (int i = 0; i < _warmupIterations; i++)
        {
            float t = Mathf.Sin(i / (float)_warmupIterations);
            float easedT = Mathf.Tan(t * 0.8f) / Mathf.Tan(0.8f);
            float newX = start.x + easedT * amplitude;
        }

        // Измерение
        sw.Start();
        for (int i = 0; i < _iterations; i++)
        {
            float time = i / (float)_iterations;

            // Реализация как в вашем методе TanAnimation
            float t = Mathf.Sin(time);
            float easedT = Mathf.Tan(t * 0.8f) / Mathf.Tan(0.8f);
            float newX = start.x + easedT * amplitude;
        }
        sw.Stop();

        UnityEngine.Debug.Log($"Tan-функция ({_iterations} вызовов): {sw.Elapsed.TotalMilliseconds:F3} мс");
    }

    void TestCotFunction()
    {
        Stopwatch sw = new Stopwatch();

        Vector3 start = Vector3.zero;
        float amplitude = 0.5f;

        // Прогрев
        for (int i = 0; i < _warmupIterations; i++)
        {
            float t = Mathf.Cos(i / (float)_warmupIterations);
            float cotTanT = 1f / Mathf.Tan(t * 0.8f);
            float cotTan = 1f / Mathf.Tan(0.8f);
            float easedT = cotTanT / cotTan;
        }

        // Измерение
        sw.Start();
        for (int i = 0; i < _iterations; i++)
        {
            float time = i / (float)_iterations;

            // Реализация как в вашем методе СonAnimation
            float t = Mathf.Cos(time);
            float cotTanT = 1f / Mathf.Tan(t * 0.8f);
            float cotTan = 1f / Mathf.Tan(0.8f);
            float easedT = cotTanT / cotTan;
        }
        sw.Stop();

        UnityEngine.Debug.Log($"Cot-функция ({_iterations} вызовов): {sw.Elapsed.TotalMilliseconds:F3} мс");
    }

    void TestASinFunction()
    {
        Stopwatch sw = new Stopwatch();

        Vector3 start = Vector3.zero;
        float amplitude = 0.5f;

        // Прогрев
        for (int i = 0; i < _warmupIterations; i++)
        {
            float time = i / (float)_warmupIterations;
            float asin = Mathf.Asin(time);
            float newY = start.y + asin * amplitude;
        }

        // Измерение
        sw.Start();
        for (int i = 0; i < _iterations; i++)
        {
            float time = i / (float)_iterations;

            // Реализация как в вашем методе ASinAnimation
            float asin = Mathf.Asin(time);
            float newY = start.y + asin * amplitude;
        }
        sw.Stop();

        UnityEngine.Debug.Log($"Arcsin-функция ({_iterations} вызовов): {sw.Elapsed.TotalMilliseconds:F3} мс");
    }

    void TestACosFunction()
    {
        Stopwatch sw = new Stopwatch();

        Vector3 start = Vector3.zero;
        float amplitude = 0.5f;

        // Прогрев
        for (int i = 0; i < _warmupIterations; i++)
        {
            float time = i / (float)_warmupIterations;
            float acos = Mathf.Acos(time);
            float newY = start.y + acos * amplitude;
        }

        // Измерение
        sw.Start();
        for (int i = 0; i < _iterations; i++)
        {
            float time = i / (float)_iterations;

            // Реализация как в вашем методе ACosAnimation
            float acos = Mathf.Acos(time);
            float newY = start.y + acos * amplitude;
        }
        sw.Stop();

        UnityEngine.Debug.Log($"Arccos-функция ({_iterations} вызовов): {sw.Elapsed.TotalMilliseconds:F3} мс");
    }

    void TestATanFunction()
    {
        Stopwatch sw = new Stopwatch();

        Vector3 start = Vector3.zero;
        float amplitude = 0.5f;

        // Прогрев
        for (int i = 0; i < _warmupIterations; i++)
        {
            float t = Mathf.Sin(i / (float)_warmupIterations);
            float atanValue = Mathf.Atan(t * 3f);
            float normalized = atanValue / (Mathf.PI / 2f);
        }

        // Измерение
        sw.Start();
        for (int i = 0; i < _iterations; i++)
        {
            float time = i / (float)_iterations;

            // Реализация как в вашем методе AtanAnimation
            float t = Mathf.Sin(time);
            float atanValue = Mathf.Atan(t * 3f);
            float normalized = atanValue / (Mathf.PI / 2f);
            float newX = start.x + normalized * amplitude;
        }
        sw.Stop();

        UnityEngine.Debug.Log($"Arctan-функция ({_iterations} вызовов): {sw.Elapsed.TotalMilliseconds:F3} мс");
    }

    void TestACotFunction()
    {
        Stopwatch sw = new Stopwatch();

        Vector3 start = Vector3.zero;
        float amplitude = 0.5f;

        // Прогрев
        for (int i = 0; i < _warmupIterations; i++)
        {
            float t = Mathf.Sin(i / (float)_warmupIterations);
            float acotValue = (Mathf.PI / 2f) - Mathf.Atan(t * 3f);
            float normalized = (acotValue - (Mathf.PI / 2f)) / (Mathf.PI / 2f);
        }

        // Измерение
        sw.Start();
        for (int i = 0; i < _iterations; i++)
        {
            float time = i / (float)_iterations;

            // Реализация как в вашем методе ACotAnimation
            float t = Mathf.Sin(time);
            float acotValue = (Mathf.PI / 2f) - Mathf.Atan(t * 3f);
            float normalized = (acotValue - (Mathf.PI / 2f)) / (Mathf.PI / 2f);
        }
        sw.Stop();

        UnityEngine.Debug.Log($"Arccot-функция ({_iterations} вызовов): {sw.Elapsed.TotalMilliseconds:F3} мс");
    }

    /// <summary>
    /// Создание тестовых объектов для измерения FPS
    /// </summary>
    void CreateTestObjects()
    {
        if (_testPrefab == null)
        {
            // Если префаб не задан, создаем простые кубы
            _testObjects = new GameObject[_objectCount];
            for (int i = 0; i < _objectCount; i++)
            {
                GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                obj.transform.position = new Vector3(i % 10, 0, i / 10);
                _testObjects[i] = obj;

                // Добавляем скрипты анимации для тестирования
                // По очереди раскомментируйте нужный вариант

                // Для теста линейной интерполяции:
                // var linear = obj.AddComponent<Linear>();
                // linear._targetPosition = new Vector3(5f, 0f, 0f);

                // Для теста сплайна Эрмита:
                // obj.AddComponent<CubicHermiteAnimation>();

                // Для теста тригонометрических функций:
                // obj.AddComponent<TrigimetricFunctions>();
            }
        }
    }

    /// <summary>
    /// Очистка тестовых объектов
    /// </summary>
    [ContextMenu("Clean Test Objects")]
    void CleanTestObjects()
    {
        if (_testObjects != null)
        {
            foreach (var obj in _testObjects)
            {
                if (obj != null)
                    DestroyImmediate(obj);
            }
            _testObjects = null;
        }
    }
}