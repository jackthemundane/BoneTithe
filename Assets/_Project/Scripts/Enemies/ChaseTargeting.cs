using UnityEngine;

public class ChaseTargeting : ITargetingStrategy
{
    public Vector2Int ChooseNextCell(Vector2Int currentCell, Vector2Int playerCell, GameContext context)
    {
        bool IsPassable(Vector2Int cell)
        {
            if (!context.Grid.IsWalkableByEnemy(cell))
                return false;

            // The goal is the player's cell — never treat that as blocked
            if (cell == playerCell)
                return true;

            return context.Occupants.IsFreeForEnemy(cell);
        }

        return Pathfinder.NextStep(currentCell, playerCell, IsPassable);
    }
}