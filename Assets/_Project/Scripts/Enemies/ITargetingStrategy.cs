using UnityEngine;

public interface ITargetingStrategy
{
    Vector2Int ChooseNextCell(Vector2Int currentCell, Vector2Int playerCell, GameContext context);
}