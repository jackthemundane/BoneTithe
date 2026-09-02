using UnityEngine;

public class HelloGrid : MonoBehaviour
{
    [SerializeField] private TextAsset levelFile;

    void Start()
    {
        if (levelFile == null)
        {
            Debug.LogError("No level file assigned.");
            return;
        }

        MazeGrid maze = MazeLoader.Load(levelFile);

        Debug.Log($"Loaded maze: {maze.Width} x {maze.Height}");

        // Print top row first so the console matches the file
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
    }
}