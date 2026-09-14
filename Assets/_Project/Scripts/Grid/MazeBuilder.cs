using UnityEngine;

public class MazeBuilder : MonoBehaviour
{
    [SerializeField] private TileVisuals tileVisuals;
    [SerializeField] private GameObject fencePrefab;
    [SerializeField] private GameObject fenceCornerPrefab;
    [SerializeField] private GameObject gateClosedPrefab;
    [SerializeField] private GameObject gateOpenPrefab;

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

        GameObject prefab;
        Quaternion rotation;

        if (IsPerimeter(cell))
        {
            prefab = GetPerimeterPrefab(cell, out rotation);
        }
        else
        {
            prefab = tileVisuals.GetPrefab(type);
            rotation = GetTileRotation(cell, type);
        }

        if (prefab == null)
            return;

        Vector3 position = maze.GridToWorld(cell);
        GameObject tile = Instantiate(prefab, position, rotation, transform);
        tile.name = $"Tile_{cell.x}_{cell.y}";

        tileObjects[cell.x, cell.y] = tile;
    }

    private bool IsPerimeter(Vector2Int cell)
    {
        return cell.x == 0
            || cell.y == 0
            || cell.x == maze.Width - 1
            || cell.y == maze.Height - 1;
    }

    private GameObject GetPerimeterPrefab(Vector2Int cell, out Quaternion rotation)
    {
        bool west = cell.x == 0;
        bool east = cell.x == maze.Width - 1;
        bool south = cell.y == 0;
        bool north = cell.y == maze.Height - 1;

        // Corners first — the model closes the SW corner at rotation 0
        if (west && south) { rotation = Quaternion.Euler(0f, 90f, 0f); return fenceCornerPrefab; }
        if (west && north) { rotation = Quaternion.Euler(0f, 180f, 0f); return fenceCornerPrefab; }
        if (east && north) { rotation = Quaternion.Euler(0f, -90f, 0f); return fenceCornerPrefab; }
        if (east && south) { rotation = Quaternion.Euler(0f, 0f, 0f); return fenceCornerPrefab; }

        // Gate replaces the exit — model runs along the south edge at rotation 0
        bool isExit = maze.GetCellType(cell) == CellType.Exit
                   || maze.GetCellType(cell) == CellType.ExitOpen;

        if (isExit)
        {
            rotation = GetEdgeRotation(west, east, south, north, 0f);
            return maze.GetCellType(cell) == CellType.ExitOpen ? gateOpenPrefab : gateClosedPrefab;
        }

        if (maze.GetCellType(cell) == CellType.KegShed)
        {
            rotation = GetTileRotation(cell, CellType.KegShed);
            return tileVisuals.GetPrefab(CellType.KegShed);
        }

        // Straight fence — model runs along the west edge at rotation 0
        rotation = GetEdgeRotation(west, east, south, north, 270f);
        return fencePrefab;
    }

    private Quaternion GetTileRotation(Vector2Int cell, CellType type)
    {
        if (type != CellType.Crypt && type != CellType.KegShed)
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

    private Quaternion GetEdgeRotation(bool west, bool east, bool south, bool north, float southOffset)
    {
        float y;

        if (south) y = 0f;
        else if (east) y = 270f;
        else if (north) y = 180f;
        else y = 90f;

        return Quaternion.Euler(0f, y + southOffset, 0f);
    }
}