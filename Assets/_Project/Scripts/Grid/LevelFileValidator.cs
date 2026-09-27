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
        int playerOne = Count(rows, '1');
        int playerTwo = Count(rows, '2');

        bool singlePlayer = starts == 1 && playerOne == 0 && playerTwo == 0;
        bool battle = starts == 0 && playerOne == 1 && playerTwo == 1;

        if (!singlePlayer && !battle)
        {
            Debug.LogError($"[{levelName}] Needs one 'P' (single player) or one '1' and one '2' (battle). Found P={starts}, 1={playerOne}, 2={playerTwo}.");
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