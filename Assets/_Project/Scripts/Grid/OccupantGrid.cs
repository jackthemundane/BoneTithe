using UnityEngine;

public enum OccupantType
{
    None,
    Player,
    Enemy
}

public class OccupantGrid
{
    private readonly OccupantType[,] occupants;

    private readonly int width;
    private readonly int height;

    public OccupantGrid(int width, int height)
    {
        this.width = width;
        this.height = height;
        occupants = new OccupantType[width, height];
    }

    private bool InBounds(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < width
            && cell.y >= 0 && cell.y < height;
    }

    public OccupantType Get(Vector2Int cell)
    {
        if (!InBounds(cell))
            return OccupantType.None;

        return occupants[cell.x, cell.y];
    }

    public void Set(Vector2Int cell, OccupantType type)
    {
        if (!InBounds(cell))
            return;

        occupants[cell.x, cell.y] = type;
    }

    public void Clear(Vector2Int cell)
    {
        Set(cell, OccupantType.None);
    }

    // True if an enemy may move into this cell.
    // The player never blocks — that's how enemies catch you.
    public bool IsFreeForEnemy(Vector2Int cell)
    {
        return Get(cell) != OccupantType.Enemy;
    }
}