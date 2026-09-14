using System.Collections.Generic;
using UnityEngine;

public class FleeTargeting : ITargetingStrategy
{
    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    public Vector2Int ChooseNextCell(Vector2Int currentCell, Vector2Int playerCell, GameContext context)
    {
        Vector2Int best = currentCell;
        float bestDistance = Vector2Int.Distance(currentCell, playerCell);

        foreach (Vector2Int direction in Directions)
        {
            Vector2Int candidate = currentCell + direction;

            if (!context.Grid.IsWalkableByEnemy(candidate))
                continue;

            if (!context.Occupants.IsFreeForEnemy(candidate))
                continue;

            float distance = Vector2Int.Distance(candidate, playerCell);

            if (distance > bestDistance)
            {
                bestDistance = distance;
                best = candidate;
            }
        }

        return best;
    }
}