using System.Collections.Generic;
using UnityEngine;

public static class MazeLoader
{

    private static readonly Dictionary<char, CellType> charMap = new Dictionary<char, CellType>
    {
        { '#', CellType.Wall },
        { '.', CellType.Floor },
        { 'E', CellType.Exit }
    };

    public static LevelData Load(TextAsset file)
    {
        string[] lines = file.text.Split('\n');

        List<string> rows = new List<string>();
        foreach (string line in lines)
        {
            string trimmed = line.Trim();
            if (trimmed.Length > 0)
                rows.Add(trimmed);
        }

        LevelFileValidator.ValidateSource(rows, file.name);

        int height = rows.Count;
        int width = rows[0].Length;

        MazeGrid maze = new MazeGrid(width, height);
        LevelData level = new LevelData(maze);

        for (int row = 0; row < height; row++)
        {
            string line = rows[row];

            for (int col = 0; col < line.Length; col++)
            {
                char c = line[col];
                Vector2Int cell = new Vector2Int(col, height - 1 - row);

                ParseCharacter(c, cell, maze, level);
            }
        }

        return level;
    }

    private static void ParseCharacter(char c, Vector2Int cell, MazeGrid maze, LevelData level)
    {
        // Entity characters sit on floor
        switch (c)
        {
            case 'P':
                maze.SetCellType(cell, CellType.Floor);
                level.SetPlayerStart(cell);
                return;

            case 'T':
                maze.SetCellType(cell, CellType.Floor);
                level.AddAura(cell);
                return;

            case 'E':
                maze.SetCellType(cell, CellType.Exit);
                level.SetExit(cell);
                return;

            case 'C':
                maze.SetCellType(cell, CellType.Crypt);
                level.AddCrypt(cell);
                return;

            case 'Z':
                maze.SetCellType(cell, CellType.Floor);
                level.AddZombie(cell);
                return;

            case 'K':
                maze.SetCellType(cell, CellType.KegShed);
                return;

            case '1':
                maze.SetCellType(cell, CellType.Floor);
                level.SetBattleStart(0, cell);
                return;

            case '2':
                maze.SetCellType(cell, CellType.Floor);
                level.SetBattleStart(1, cell);
                return;
        }

        // Otherwise it's terrain
        if (charMap.TryGetValue(c, out CellType type))
            maze.SetCellType(cell, type);
        else
            Debug.LogWarning($"Unknown character '{c}' at {cell}");
    }
}