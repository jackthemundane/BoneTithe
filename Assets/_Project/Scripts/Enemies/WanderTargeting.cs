using System.Collections.Generic;
using UnityEngine;

public class WanderTargeting : ITargetingStrategy
{
    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    private Vector2Int lastDirection = Vector2Int.zero;

    public Vector2Int ChooseNextCell(Vector2Int currentCell, Vector2Int playerCell, GameContext context)
    {
        List<Vector2Int> options = new List<Vector2Int>();

        foreach (Vector2Int dir in Directions)
        {
            Vector2Int candidate = currentCell + dir;

            if (!context.Grid.IsWalkableByEnemy(candidate))
                continue;

            // ── new ──
            if (!context.Occupants.IsFreeForEnemy(candidate))
                continue;

            options.Add(dir);
        }

        if (options.Count == 0)
            return currentCell;

        if (options.Count > 1)
            options.Remove(-lastDirection);

        Vector2Int chosen = options[Random.Range(0, options.Count)];
        lastDirection = chosen;

        return currentCell + chosen;
    }
}