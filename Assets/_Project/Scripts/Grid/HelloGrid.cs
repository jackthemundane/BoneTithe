using UnityEngine;

public class HelloGrid : MonoBehaviour
{
    void Start()
    {
        // Build a small 5x4 grid
        MazeGrid maze = new MazeGrid(5, 4);

        // Carve a wall down the middle column
        maze.SetCellType(new Vector2Int(2, 0), CellType.Wall);
        maze.SetCellType(new Vector2Int(2, 1), CellType.Wall);
        maze.SetCellType(new Vector2Int(2, 2), CellType.Wall);

        // Print the grid, top row first
        for (int y = maze.Height - 1; y >= 0; y--)
        {
            string row = "";
            for (int x = 0; x < maze.Width; x++)
            {
                CellType type = maze.GetCellType(new Vector2Int(x, y));
                row += (type == CellType.Wall) ? "#" : ".";
            }
            Debug.Log($"y={y}  {row}");
        }

        // Walkability
        Debug.Log($"(0,0) walkable? {maze.IsWalkable(new Vector2Int(0, 0))}");
        Debug.Log($"(2,1) walkable? {maze.IsWalkable(new Vector2Int(2, 1))}");
        Debug.Log($"(-1,0) walkable? {maze.IsWalkable(new Vector2Int(-1, 0))}");
        Debug.Log($"(99,99) walkable? {maze.IsWalkable(new Vector2Int(99, 99))}");

        // Coordinate conversion
        Vector3 world = maze.GridToWorld(new Vector2Int(3, 2));
        Debug.Log($"Grid (3,2) -> World {world}");
        Debug.Log($"World {world} -> Grid {maze.WorldToGrid(world)}");
    }
}