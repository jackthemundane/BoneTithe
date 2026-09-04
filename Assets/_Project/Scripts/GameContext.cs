using UnityEngine;

public class GameContext
{
    public MazeGrid Grid { get; }
    public MazeBuilder Builder { get; }
    public TreasureManager Treasure { get; }
    public Vector2Int ExitCell { get; }
    public OccupantGrid Occupants { get; }

    public GameContext(MazeGrid grid, MazeBuilder builder, TreasureManager treasure, Vector2Int exitCell, OccupantGrid occupants)
    {
        Grid = grid;
        Builder = builder;
        Treasure = treasure;
        ExitCell = exitCell;
        Occupants = occupants;
    }
}