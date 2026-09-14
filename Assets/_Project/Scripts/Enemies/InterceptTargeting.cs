using UnityEngine;

public class InterceptTargeting : ITargetingStrategy
{
    private readonly int leadDistance;

    private Vector2Int lastPlayerCell;
    private bool hasSeenPlayer;
    public Vector2Int LastGoal { get; private set; }

    public InterceptTargeting(int lead)
    {
        leadDistance = lead;
    }

    public Vector2Int ChooseNextCell(Vector2Int currentCell, Vector2Int playerCell, GameContext context)
    {
        Vector2Int heading = hasSeenPlayer ? playerCell - lastPlayerCell : Vector2Int.zero;

        lastPlayerCell = playerCell;
        hasSeenPlayer = true;

        Vector2Int goal = PickGoal(playerCell, heading, context);
        LastGoal = goal;

        bool IsPassable(Vector2Int cell)
        {
            if (!context.Grid.IsWalkableByEnemy(cell))
                return false;

            // The goal itself is never treated as blocked
            if (cell == goal)
                return true;

            return context.Occupants.IsFreeForEnemy(cell);
        }

        return Pathfinder.NextStep(currentCell, goal, IsPassable);
    }

    private Vector2Int PickGoal(Vector2Int playerCell, Vector2Int heading, GameContext context)
    {
        if (heading == Vector2Int.zero)
            return playerCell;

        heading = new Vector2Int(
        Mathf.Clamp(heading.x, -1, 1),
        Mathf.Clamp(heading.y, -1, 1));

        for (int lead = leadDistance; lead > 0; lead--)
        {
            Vector2Int candidate = playerCell + heading * lead;

            if (context.Grid.IsWalkableByEnemy(candidate))
                return candidate;
        }

        return playerCell;
    }
}