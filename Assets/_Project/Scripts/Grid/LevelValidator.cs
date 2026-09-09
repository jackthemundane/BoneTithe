using System.Collections.Generic;
using UnityEngine;

public static class LevelValidator
{
    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    public static void ValidateSource(List<string> rows, string levelName)
    {
        if (rows.Count == 0)
        {
            Debug.LogError($"[{levelName}] Level file is empty.");
            return;
        }

        int expected = rows[0].Length;

        for (int row = 0; row < rows.Count; row++)
            if (rows[row].Length != expected)
                Debug.LogError($"[{levelName}] Row {row} is {rows[row].Length} characters, expected {expected}.");

        int starts = Count(rows, 'P');
        int exits = Count(rows, 'E');
        int treasure = Count(rows, 'T');

        if (starts != 1)
            Debug.LogError($"[{levelName}] Found {starts} player starts, expected exactly 1.");

        if (exits != 1)
            Debug.LogError($"[{levelName}] Found {exits} exits, expected exactly 1.");

        if (treasure == 0)
            Debug.LogError($"[{levelName}] No treasure — the exit can never unlock.");
    }

    private static int Count(List<string> rows, char target)
    {
        int total = 0;

        foreach (string row in rows)
            foreach (char c in row)
                if (c == target)
                    total++;

        return total;
    }

    public static void Validate(LevelData data, string levelName)
    {
        MazeGrid grid = data.Grid;
        HashSet<Vector2Int> reached = Reachable(grid, data.PlayerStart);

        if (!TouchesReached(data.ExitCell, reached))
            Debug.LogError($"[{levelName}] Exit at {data.ExitCell} is walled off from the player start.");

        foreach (Vector2Int treasure in data.TreasurePositions)
            if (!reached.Contains(treasure))
                Debug.LogError($"[{levelName}] Treasure at {treasure} is unreachable.");

        int stranded = 0;
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                if (grid.IsWalkable(cell) && !reached.Contains(cell))
                {
                    stranded++;
                    Debug.LogWarning($"[{levelName}] Walkable cell {cell} is cut off.");
                }
            }
        }

        if (stranded == 0)
            Debug.Log($"[{levelName}] Connectivity OK — {reached.Count} cells reachable.");
    }

    private static HashSet<Vector2Int> Reachable(MazeGrid grid, Vector2Int start)
    {
        HashSet<Vector2Int> seen = new HashSet<Vector2Int> { start };
        Queue<Vector2Int> frontier = new Queue<Vector2Int>();
        frontier.Enqueue(start);

        while (frontier.Count > 0)
        {
            Vector2Int cell = frontier.Dequeue();

            foreach (Vector2Int direction in Directions)
            {
                Vector2Int next = cell + direction;

                if (seen.Contains(next)) continue;
                if (!grid.IsWalkable(next)) continue;

                seen.Add(next);
                frontier.Enqueue(next);
            }
        }

        return seen;
    }

    private static bool TouchesReached(Vector2Int cell, HashSet<Vector2Int> reached)
    {
        foreach (Vector2Int direction in Directions)
            if (reached.Contains(cell + direction))
                return true;

        return false;
    }
}