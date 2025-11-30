using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic; // ← для List<T>
using Unity.AI.Navigation;            // ← для NavMeshSurface

public class TilemapToNavMesh : MonoBehaviour
{
    public Tilemap terrainTilemap; // Ссылка на ваш Tilemap
    public TileBase walkableTile;  // Тайл, по которому можно ходить (например, grassTile)
    public GameObject navMeshObject; // Объект, куда будет помещен сгенерированный mesh

    private MeshFilter meshFilter;
    private MeshCollider meshCollider;
    private Mesh mesh;

    void Start()
    {
        if (navMeshObject == null)
        {
            navMeshObject = new GameObject("GeneratedNavMesh");
            navMeshObject.layer = LayerMask.NameToLayer("Default"); // Убедитесь, что слой "Default" включен в NavMesh
            meshFilter = navMeshObject.AddComponent<MeshFilter>();
            meshCollider = navMeshObject.AddComponent<MeshCollider>();
            mesh = new Mesh();
            meshFilter.mesh = mesh;
        }

        GenerateNavMesh();
    }

    void GenerateNavMesh()
    {
        if (terrainTilemap == null) return;

        // Получаем все ячейки, которые содержат проходимый тайл
        BoundsInt bounds = terrainTilemap.cellBounds;
        Vector3Int min = bounds.min;
        Vector3Int max = bounds.max;

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        int vertexIndex = 0;

        for (int x = min.x; x < max.x; x++)
        {
            for (int y = min.y; y < max.y; y++)
            {
                Vector3Int cellPos = new Vector3Int(x, y, 0);
                TileBase tile = terrainTilemap.GetTile(cellPos);

                if (tile == walkableTile) // Только проходимые тайлы
                {
                    // Добавляем квадратный mesh для каждой клетки
                    Vector3 worldPos = terrainTilemap.CellToWorld(cellPos);

                    // Квадрат: 4 вершины
                    Vector3 bottomLeft = worldPos + new Vector3(0, 0, 0);
                    Vector3 bottomRight = worldPos + new Vector3(1, 0, 0);
                    Vector3 topLeft = worldPos + new Vector3(0, 1, 0);
                    Vector3 topRight = worldPos + new Vector3(1, 1, 0);

                    vertices.Add(bottomLeft);
                    vertices.Add(bottomRight);
                    vertices.Add(topLeft);
                    vertices.Add(topRight);

                    // UVs (можно оставить 0,0 если не нужна текстура)
                    uvs.Add(new Vector2(0, 0));
                    uvs.Add(new Vector2(1, 0));
                    uvs.Add(new Vector2(0, 1));
                    uvs.Add(new Vector2(1, 1));

                    // Треугольники: два треугольника на квадрат
                    triangles.Add(vertexIndex + 0);
                    triangles.Add(vertexIndex + 1);
                    triangles.Add(vertexIndex + 2);

                    triangles.Add(vertexIndex + 1);
                    triangles.Add(vertexIndex + 3);
                    triangles.Add(vertexIndex + 2);

                    vertexIndex += 4;
                }
            }
        }

        mesh.Clear();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.uv = uvs.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        // Применяем коллайдер
        meshCollider.sharedMesh = mesh;

        Debug.Log($"Сгенерировано {vertices.Count} вершин и {triangles.Count / 3} треугольников для NavMesh.");
    }

    // Вызовите этот метод после генерации карты, чтобы обновить NavMesh
    public void UpdateNavMesh()
    {
        GenerateNavMesh();
        BakeNavMesh();
    }

    void BakeNavMesh()
    {
        // Найдите NavMeshSurface (если он есть)
        NavMeshSurface surface = Object.FindFirstObjectByType<NavMeshSurface>();
        if (surface != null)
        {
            surface.BuildNavMesh();
            Debug.Log("NavMesh перестроен.");
        }
        else
        {
            Debug.LogWarning("NavMeshSurface не найден. Убедитесь, что он добавлен на сцену.");
        }
    }
}