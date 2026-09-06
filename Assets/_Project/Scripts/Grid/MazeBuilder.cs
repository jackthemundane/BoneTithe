using UnityEngine;

public class MazeBuilder : MonoBehaviour
{
    [SerializeField] private TileVisuals tileVisuals;

    private GameObject[,] tileObjects;
    private MazeGrid maze;

    private static readonly Vector2Int[] Neighbours =
{
    Vector2Int.up,
    Vector2Int.down,
    Vector2Int.left,
    Vector2Int.right
};

    public void Build(MazeGrid grid)
    {
        maze = grid;
        tileVisuals.Initialize();

        tileObjects = new GameObject[maze.Width, maze.Height];

        for (int x = 0; x < maze.Width; x++)
        {
            for (int y = 0; y < maze.Height; y++)
            {
                SpawnTile(new Vector2Int(x, y));
            }
        }
    }

    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        tileObjects = null;
    }

    private void SpawnTile(Vector2Int cell)
    {
        CellType type = maze.GetCellType(cell);
        GameObject prefab = tileVisuals.GetPrefab(type);

        if (prefab == null)
            return;

        Vector3 position = maze.GridToWorld(cell);
        Quaternion rotation = GetTileRotation(cell, type);
        GameObject tile = Instantiate(prefab, position, rotation, transform);
        tile.name = $"Tile_{cell.x}_{cell.y}";

        tileObjects[cell.x, cell.y] = tile;
    }

    private Quaternion GetTileRotation(Vector2Int cell, CellType type)
    {
        if (type != CellType.Crypt)
            return Quaternion.identity;

        foreach (Vector2Int offset in Neighbours)
        {
            if (!maze.IsWalkable(cell + offset))
                continue;

            // Grid y maps to world z
            Vector3 look = new Vector3(offset.x, 0f, offset.y);
            return Quaternion.LookRotation(look);
        }

        return Quaternion.identity;
    }

    public void ReplaceTile(Vector2Int cell)
    {
        GameObject existing = tileObjects[cell.x, cell.y];

        if (existing != null)
            Destroy(existing);

        SpawnTile(cell);
    }
}