using UnityEngine;
using VContainer;

/// <summary>
/// Компонент размещённого в  игровом мире объекта.
/// </summary>
public class WorldObject : MonoBehaviour
{
    public string ObjectId;
    public Vector2Int Position;
    public Vector2Int Size = Vector2Int.one;

    [Inject] private WorldContext _context;

    private void OnDestroy()
    {
        if (_context == null) return;

        // Освобождаем весь футпринт, а не только левую нижнюю клетку
        for (int x = Position.x; x < Position.x + Size.x; x++)
            for (int y = Position.y; y < Position.y + Size.y; y++)
                _context.MarkUnoccupied(new Vector2Int(x, y));
    }
}
