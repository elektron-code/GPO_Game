using UnityEngine;
using UnityEngine.Tilemaps;

public class RiverGeneration
{
    private BiomeGeneratorTilemap biomeGenerator;
    private Tilemap terrainTilemap;
    private float[,] heightMap;
    private int width, height;
    private TileBase riverTile;

    private float[,] riverWidthMap; // Карта ширины реки

    public RiverGeneration(BiomeGeneratorTilemap biomeGenerator, TileBase riverTile)
    {
        this.biomeGenerator = biomeGenerator;
        this.terrainTilemap = biomeGenerator.terrainTilemap;
        this.heightMap = biomeGenerator.heightMap;
        this.width = biomeGenerator.width;
        this.height = biomeGenerator.height;
        this.riverTile = biomeGenerator.testTitle;

        // Инициализация карты ширины реки
        riverWidthMap = new float[width, height];
    }

    /// <summary>
    /// Генерирует реки с использованием L-системы, учитывающей высотную карту.
    /// </summary>
    public void GenerateRivers()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (heightMap[x, y] > 0.7f && IsLocalMaximum(x, y))
                {
                    string lSystemString = ApplyLSystem("F", 5); // Генерация строки L-системы
                    DrawRiverFromLSystem(x, y, lSystemString);
                }
            }
        }
    }

    /// <summary>
    /// Применяет правила L-системы для генерации строки.
    /// </summary>
    private string ApplyLSystem(string axiom, int iterations)
    {
        string current = axiom;

        // Правила L-системы
        System.Collections.Generic.Dictionary<char, string> rules = new System.Collections.Generic.Dictionary<char, string>
        {
            { 'F', "FF+[+F-F-F]-[-F+F+F]" } // Пример правила для реки
        };

        for (int i = 0; i < iterations; i++)
        {
            string next = "";
            foreach (char c in current)
            {
                if (rules.ContainsKey(c))
                {
                    next += rules[c];
                }
                else
                {
                    next += c;
                }
            }
            current = next;
        }

        return current;
    }

    /// <summary>
    /// Рисует реку на основе строки L-системы, учитывая высотную карту.
    /// </summary>
    private void DrawRiverFromLSystem(int startX, int startY, string lSystemString)
    {
        int x = startX, y = startY;
        Vector2Int direction = Vector2Int.down; // Начальное направление
        System.Collections.Generic.Stack<Vector2Int> positions = new System.Collections.Generic.Stack<Vector2Int>();
        System.Collections.Generic.Stack<Vector2Int> directions = new System.Collections.Generic.Stack<Vector2Int>();

        float currentWidth = 1.5f; // Начальная ширина реки у истока
        float minRiverWidth = 0.5f; // Минимальная ширина реки
        float maxRiverWidth = 3.0f; // Максимальная ширина реки

        foreach (char command in lSystemString)
        {
            switch (command)
            {
                case 'F': // Двигаться вперед
                    Vector2Int bestDirection = FindLowestNeighbor(x, y);
                    x += bestDirection.x;
                    y += bestDirection.y;

                    // Уменьшаем ширину реки по мере продвижения
                    currentWidth = Mathf.Max(currentWidth * 0.98f, minRiverWidth);
                    riverWidthMap[x, y] = currentWidth;

                    // Рисуем реку с учетом ширины
                    DrawRiverSegment(x, y, currentWidth);
                    break;

                case '+': // Поворот вправо
                    direction = Rotate(direction, -90);
                    break;

                case '-': // Поворот влево
                    direction = Rotate(direction, 90);
                    break;

                case '[': // Сохранить текущее состояние
                    positions.Push(new Vector2Int(x, y));
                    directions.Push(direction);
                    break;

                case ']': // Восстановить предыдущее состояние
                    if (positions.Count > 0 && directions.Count > 0)
                    {
                        Vector2Int pos = positions.Pop();
                        x = pos.x;
                        y = pos.y;
                        direction = directions.Pop();

                        // При восстановлении состояния можно уменьшить ширину
                        currentWidth = Mathf.Min(currentWidth * 0.95f, maxRiverWidth);
                    }
                    break;
            }
        }
    }

    /// <summary>
    /// Находит соседнюю клетку с минимальной высотой.
    /// </summary>
    private Vector2Int FindLowestNeighbor(int x, int y)
    {
        float minHeight = heightMap[x, y];
        Vector2Int bestDirection = Vector2Int.zero;

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue; // Исключаем текущую позицию

                int nx = x + dx;
                int ny = y + dy;

                if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                {
                    if (heightMap[nx, ny] < minHeight)
                    {
                        minHeight = heightMap[nx, ny];
                        bestDirection = new Vector2Int(dx, dy);

                        // Увеличиваем ширину, если река впадает в более низкую область
                        if (heightMap[nx, ny] < heightMap[x, y] - 0.1f)
                        {
                            riverWidthMap[nx, ny] *= 1.2f; // Увеличение ширины
                        }
                    }
                }
            }
        }

        return bestDirection;
    }

    /// <summary>
    /// Поворачивает направление на заданный угол.
    /// </summary>
    private Vector2Int Rotate(Vector2Int direction, int angle)
    {
        // Упрощенный поворот на 90 градусов
        if (angle == 90)
        {
            return new Vector2Int(-direction.y, direction.x);
        }
        else if (angle == -90)
        {
            return new Vector2Int(direction.y, -direction.x);
        }
        return direction;
    }

    /// <summary>
    /// Рисует сегмент реки с учетом ширины.
    /// </summary>
    private void DrawRiverSegment(int x, int y, float width)
    {
        int radius = Mathf.CeilToInt(width / 2); // Радиус рисуемого сегмента

        for (int dx = -radius; dx <= radius; dx++)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                int nx = x + dx;
                int ny = y + dy;

                // Проверяем, находится ли точка внутри радиуса
                if (dx * dx + dy * dy <= radius * radius)
                {
                    SetRiverTile(nx, ny);
                }
            }
        }
    }

    /// <summary>
    /// Устанавливает тайл реки в указанной позиции.
    /// </summary>
    private void SetRiverTile(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            terrainTilemap.SetTile(new Vector3Int(x, y, 0), riverTile);
        }
    }

    /// <summary>
    /// Проверяет, является ли клетка локальным максимумом высоты.
    /// </summary>
    private bool IsLocalMaximum(int x, int y)
    {
        float currentHeight = heightMap[x, y];
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                int nx = x + dx;
                int ny = y + dy;
                if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                {
                    if (heightMap[nx, ny] > currentHeight)
                    {
                        return false;
                    }
                }
            }
        }
        return true;
    }
}