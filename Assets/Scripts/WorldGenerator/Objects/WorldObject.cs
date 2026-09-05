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
        if (_context != null)
            _context.MarkUnoccupied(Position);
    }
}
