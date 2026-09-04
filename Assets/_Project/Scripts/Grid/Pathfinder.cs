using System;
using System.Collections.Generic;
using UnityEngine;

public static class Pathfinder
{
    private static readonly Vector2Int[] Neighbours =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    // Returns the next cell to step toward, or start if no path exists.
    public static Vector2Int NextStep(Vector2Int start, Vector2Int goal, Func<Vector2Int, bool> isPassable)
    {
        if (start == goal)
            return start;

        Queue<Vector2Int> frontier = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();

        frontier.Enqueue(start);
        cameFrom[start] = start;

        bool found = false;

        while (frontier.Count > 0)
        {
            Vector2Int current = frontier.Dequeue();

            if (current == goal)
            {
                found = true;
                break;
            }

            foreach (Vector2Int offset in Neighbours)
            {
                Vector2Int next = current + offset;

                if (cameFrom.ContainsKey(next))
                    continue;

                if (!isPassable(next))
                    continue;

                frontier.Enqueue(next);
                cameFrom[next] = current;
            }
        }

        if (!found)
            return start;

        // Walk backwards from the goal until we reach the cell adjacent to start
        Vector2Int step = goal;

        while (cameFrom[step] != start)
            step = cameFrom[step];

        return step;
    }
}