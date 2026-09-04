using UnityEngine;

public class MazeBuilder : MonoBehaviour
{
    [SerializeField] private TileVisuals tileVisuals;

    private GameObject[,] tileObjects;
    private MazeGrid maze;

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
        GameObject tile = Instantiate(prefab, position, Quaternion.identity, transform);
        tile.name = $"Tile_{cell.x}_{cell.y}";

        tileObjects[cell.x, cell.y] = tile;
    }

    public void ReplaceTile(Vector2Int cell)
    {
        GameObject existing = tileObjects[cell.x, cell.y];

        if (existing != null)
            Destroy(existing);

        SpawnTile(cell);
    }
}