using UnityEngine;

public class GameContext
{
    public MazeGrid Grid { get; }
    public MazeBuilder Builder { get; }
    public TreasureManager Treasure { get; }
    public AuraPickupManager AuraPickups { get; }
    public Vector2Int ExitCell { get; }
    public OccupantGrid Occupants { get; }
    public GameState State { get; }
    public CryptManager Crypts { get; }

    public GameContext(
        MazeGrid grid,
        MazeBuilder builder,
        TreasureManager treasure,
        AuraPickupManager auraPickups,
        Vector2Int exitCell,
        OccupantGrid occupants,
        CryptManager crypts,
        GameState state)
    {
        Grid = grid;
        Builder = builder;
        Treasure = treasure;
        AuraPickups = auraPickups;
        ExitCell = exitCell;
        Occupants = occupants;
        Crypts = crypts;
        State = state;
    }
}