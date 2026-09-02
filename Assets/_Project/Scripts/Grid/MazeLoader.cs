using System.Collections.Generic;
using UnityEngine;

public static class MazeLoader
{
    private static readonly Dictionary<char, CellType> charMap = new Dictionary<char, CellType>
    {
        { '#', CellType.Wall },
        { '.', CellType.Floor }
    };

    public static MazeGrid Load(TextAsset file)
    {
        string[] lines = file.text.Split('\n');

        // Trim each line and drop any empty ones (trailing newline at end of file)
        List<string> rows = new List<string>();
        foreach (string line in lines)
        {
            string trimmed = line.Trim();
            if (trimmed.Length > 0)
                rows.Add(trimmed);
        }

        int height = rows.Count;
        int width = rows[0].Length;

        MazeGrid maze = new MazeGrid(width, height);

        for (int row = 0; row < height; row++)
        {
            string line = rows[row];

            for (int col = 0; col < line.Length; col++)
            {
                char c = line[col];

                // Row 0 is the TOP of the file, which is the HIGHEST y
                int x = col;
                int y = height - 1 - row;

                if (charMap.TryGetValue(c, out CellType type))
                    maze.SetCellType(new Vector2Int(x, y), type);
                else
                    Debug.LogWarning($"Unknown character '{c}' at row {row}, col {col}");
            }
        }

        return maze;
    }
}