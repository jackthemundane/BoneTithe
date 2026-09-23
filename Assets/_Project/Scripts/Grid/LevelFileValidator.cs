using System.Collections.Generic;
using UnityEngine;

public static class LevelFileValidator
{
    public static void ValidateSource(List<string> rows, string levelName)
    {
        if (rows.Count == 0)
        {
            Debug.LogError($"[{levelName}] Level file is empty.");
            return;
        }

        int expected = rows[0].Length;

        for (int row = 0; row < rows.Count; row++)
        {
            if (rows[row].Length != expected)
            {
                Debug.LogError($"[{levelName}] Row {row} is {rows[row].Length} characters, expected {expected}.");
            }
        }

        int starts = Count(rows, 'P');
        int exits = Count(rows, 'E');

        if (starts != 1)
        {
            Debug.LogError($"[{levelName}] Found {starts} player starts, expected exactly 1.");
        }

        if (exits != 1)
        {
            Debug.LogError($"[{levelName}] Found {exits} exits, expected exactly 1.");
        }
    }

    private static int Count(List<string> rows, char target)
    {
        int total = 0;

        foreach (string row in rows)
        {
            foreach (char c in row)
            {
                if (c == target)
                {
                    total++;
                }
            }
        }

        return total;
    }
}