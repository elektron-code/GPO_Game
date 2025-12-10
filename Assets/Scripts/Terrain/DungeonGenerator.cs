using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class DungeonGenerator : MonoBehaviour
{
    [Header("Размеры")]
    public int width = 80;
    public int height = 50;
    public int minRoomSize = 13;
    public int maxRoomSize = 40;
    public int padding = 2;

    [Header("Клеточный автомат")]
    public int caIterations = 3;
    public int birthLimit = 10;
    public int deathLimit = 3;

    [Header("Отображение")]
    public Tilemap tilemap;

    // Основные тайлы
    public TileBase floorTile; 
    public TileBase wallTile; 

    // Рёбра пола (пол рядом со стеной в одном направлении)
    public TileBase wallFloorTile;           
    public TileBase wallFloorTopTile;        
    public TileBase wallFloorRightTile;      
    public TileBase wallFloorLeftTile;    

    // Угловые тайлы (пол рядом со стенами в двух направлениях)
    public TileBase wallFloorTopLeftTile;    
    public TileBase wallFloorTopRightTile;  
    public TileBase wallFloorBottomLeftTile; 
    public TileBase wallFloorBottomRightTile;


    private int[,] grid; // 0 = стена, 1 = пол
    private List<Room> rooms = new List<Room>();

    void Start()
    {
        Generate();
    }

    public void Generate()
    {
        if (tilemap == null || floorTile == null || wallTile == null)
        {
            Debug.LogError("Tilemap или тайлы не назначены!");
            return;
        }

        grid = new int[height, width];
        rooms.Clear();

        // 1. Бинарное разбиение
        var root = new Cell(0, 0, width, height);
        SplitCell(root);

        // 2. Создание комнат
        foreach (var cell in GetAllLeafCells(root))
        {
            var room = CreateRoomInCell(cell);
            if (room != null)
                rooms.Add(room);
        }

        // 3. Соединение комнат извилистыми коридорами
        ConnectRooms();

        // 4. Клеточный автомат (сохраняет пол, сглаживает стены)
        RunCellularAutomaton();

        // 5. Рендер: пол и стены
        Render();

        Debug.Log($"Сгенерировано комнат: {rooms.Count}");
    }

    void SplitCell(Cell cell)
    {
        int minSizeToSplit = minRoomSize * 2 + padding * 4;
        bool splitHorizontal = cell.width > cell.height;

        if (splitHorizontal)
        {
            if (cell.width < minSizeToSplit) return;
        }
        else
        {
            if (cell.height < minSizeToSplit) return;
        }

        Cell child1, child2;
        if (splitHorizontal)
        {
            int minSplit = Mathf.Max(1, cell.width / 3);
            int maxSplit = Mathf.Min(cell.width - 1, cell.width * 2 / 3);
            if (minSplit >= maxSplit) return;
            int split = Random.Range(minSplit, maxSplit + 1);
            child1 = new Cell(cell.x, cell.y, split, cell.height);
            child2 = new Cell(cell.x + split, cell.y, cell.width - split, cell.height);
        }
        else
        {
            int minSplit = Mathf.Max(1, cell.height / 3);
            int maxSplit = Mathf.Min(cell.height - 1, cell.height * 2 / 3);
            if (minSplit >= maxSplit) return;
            int split = Random.Range(minSplit, maxSplit + 1);
            child1 = new Cell(cell.x, cell.y, cell.width, split);
            child2 = new Cell(cell.x, cell.y + split, cell.width, cell.height - split);
        }

        cell.left = child1;
        cell.right = child2;
        SplitCell(child1);
        SplitCell(child2);
    }

    List<Cell> GetAllLeafCells(Cell cell)
    {
        var leaves = new List<Cell>();
        if (cell.IsLeaf())
            leaves.Add(cell);
        else
        {
            if (cell.left != null) leaves.AddRange(GetAllLeafCells(cell.left));
            if (cell.right != null) leaves.AddRange(GetAllLeafCells(cell.right));
        }
        return leaves;
    }

    Room CreateRoomInCell(Cell cell)
    {
        int maxW = Mathf.Min(cell.width - 2 * padding, maxRoomSize);
        int maxH = Mathf.Min(cell.height - 2 * padding, maxRoomSize);
        if (maxW < minRoomSize || maxH < minRoomSize) return null;

        int roomWidth = Random.Range(minRoomSize, maxW + 1);
        int roomHeight = Random.Range(minRoomSize, maxH + 1);

        int x = cell.x + padding + Random.Range(0, cell.width - roomWidth - 2 * padding + 1);
        int y = cell.y + padding + Random.Range(0, cell.height - roomHeight - 2 * padding + 1);

        var room = new Room(x, y, roomWidth, roomHeight);
        FillRect(room.x, room.y, room.w, room.h, 1);
        return room;
    }

    void ConnectRooms()
    {
        if (rooms.Count < 2) return;

        // Соединяем последовательно (можно улучшить до минимального остовного дерева, но для простоты — по порядку)
        for (int i = 1; i < rooms.Count; i++)
        {
            ConnectRooms(rooms[i - 1], rooms[i]);
        }
    }

    void ConnectRooms(Room a, Room b)
    {
        int startX = a.x + a.w / 2;
        int startY = a.y + a.h / 2;
        int endX = b.x + b.w / 2;
        int endY = b.y + b.h / 2;

        int currentX = startX;
        int currentY = startY;

        int steps = 0;
        int maxSteps = (width + height) * 3; // защита от зацикливания

        while ((currentX != endX || currentY != endY) && steps < maxSteps)
        {
            // Сначала решаем: двигаться к цели или "блуждать"
            if (Random.value < 0.7f)
            {
                // Движемся ближе к цели (манхэттенское направление)
                if (currentX != endX)
                    currentX += (endX > currentX) ? 1 : -1;
                else if (currentY != endY)
                    currentY += (endY > currentY) ? 1 : -1;
            }
            else
            {
                // Случайный ход (для извилистости)
                switch (Random.Range(0, 4))
                {
                    case 0: currentX++; break;
                    case 1: currentX--; break;
                    case 2: currentY++; break;
                    case 3: currentY--; break;
                }
            }

            // Ограничиваем границами
            currentX = Mathf.Clamp(currentX, 0, width - 1);
            currentY = Mathf.Clamp(currentY, 0, height - 1);

            // Рисуем "толстый" коридор (радиус = 1)
            WidenCorridor(currentX, currentY, 1);

            steps++;
        }

        // На всякий случай соединяем конечную точку тоже
        WidenCorridor(endX, endY, 1);
    }

    void WidenCorridor(int x, int y, int radius = 1)
    {
        for (int dy = -radius; dy <= radius; dy++)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                int nx = x + dx;
                int ny = y + dy;
                if (InBounds(ny, nx))
                    grid[ny, nx] = 1;
            }
        }
    }

    void RunCellularAutomaton()
    {
        // Фиксируем существующие проходы — они НИКОГДА не станут стеной
        bool[,] fixedPassage = new bool[height, width];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                if (grid[y, x] == 1)
                    fixedPassage[y, x] = true;

        for (int iter = 0; iter < caIterations; iter++)
        {
            int[,] newGrid = new int[height, width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (fixedPassage[y, x])
                    {
                        newGrid[y, x] = 1;
                        continue;
                    }

                    int wallCount = GetWallCount(x, y);
                    if (grid[y, x] == 1)
                    {
                        newGrid[y, x] = wallCount > deathLimit ? 0 : 1;
                    }
                    else
                    {
                        newGrid[y, x] = wallCount >= birthLimit ? 1 : 0;
                    }
                }
            }
            grid = newGrid;
        }
    }

    int GetWallCount(int x, int y)
    {
        int count = 0;
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0) continue;
                int nx = x + dx;
                int ny = y + dy;
                if (!InBounds(ny, nx) || grid[ny, nx] == 0)
                    count++;
            }
        }
        return count;
    }

    bool InBounds(int y, int x) => y >= 0 && y < height && x >= 0 && x < width;

    void FillRect(int x, int y, int w, int h, int val)
    {
        for (int dy = 0; dy < h; dy++)
            for (int dx = 0; dx < w; dx++)
                if (InBounds(y + dy, x + dx))
                    grid[y + dy, x + dx] = val;
    }

    void Render()
    {
        tilemap.ClearAllTiles();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3Int pos = new Vector3Int(x, -y, 0);
                TileBase tileToPlace;

                if (grid[y, x] == 1)
                {
                    // Проверяем соседей: за пределами карты = стена
                    bool wallAbove = (y - 1 < 0) || (grid[y - 1, x] == 0);
                    bool wallBelow = (y + 1 >= height) || (grid[y + 1, x] == 0);
                    bool wallLeft = (x - 1 < 0) || (grid[y, x - 1] == 0);
                    bool wallRight = (x + 1 >= width) || (grid[y, x + 1] == 0);

                    // === УГЛЫ ===
                    if (wallAbove && wallLeft)
                        tileToPlace = wallFloorTopLeftTile;
                    else if (wallAbove && wallRight)
                        tileToPlace = wallFloorTopRightTile;
                    else if (wallBelow && wallLeft)
                        tileToPlace = wallFloorBottomLeftTile;
                    else if (wallBelow && wallRight)
                        tileToPlace = wallFloorBottomRightTile;
                    // === РЁБРА ===
                    else if (wallAbove)
                        tileToPlace = wallFloorTile;           // стена сверху
                    else if (wallBelow)
                        tileToPlace = wallFloorTopTile;        // ← стена СНИЗУ → тайл "top" (как ты просил)
                    else if (wallLeft)
                        tileToPlace = wallFloorRightTile;      // стена слева
                    else if (wallRight)
                        tileToPlace = wallFloorLeftTile;       // стена справа
                    else
                        tileToPlace = floorTile;
                }
                else
                {
                    tileToPlace = wallTile; // обычная стена
                }

                tilemap.SetTile(pos, tileToPlace);
            }
        }
    }

    // Вспомогательные классы
    class Cell
    {
        public int x, y, width, height;
        public Cell left, right;
        public Cell(int x, int y, int w, int h)
        {
            this.x = x;
            this.y = y;
            this.width = w;
            this.height = h;
        }
        public bool IsLeaf() => left == null && right == null;
    }

    class Room
    {
        public int x, y, w, h;
        public Room(int x, int y, int w, int h)
        {
            this.x = x;
            this.y = y;
            this.w = w;
            this.h = h;
        }
    }
}