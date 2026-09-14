using UnityEngine;

public class GameContext
{
    public MazeGrid Grid { get; }
    public MazeBuilder Builder { get; }
    public TreasureManager Treasure { get; }
    public AuraPickupManager AuraPickups { get; }
    public KegDispenserManager KegDispensers { get; }
    public Vector2Int ExitCell { get; }
    public OccupantGrid Occupants { get; }
    public GameState State { get; }

    public GameContext(
        MazeGrid grid,
        MazeBuilder builder,
        TreasureManager treasure,
        AuraPickupManager auraPickups,
        KegDispenserManager kegDispensers,
        Vector2Int exitCell,
        OccupantGrid occupants,
        GameState state)
    {
        Grid = grid;
        Builder = builder;
        Treasure = treasure;
        AuraPickups = auraPickups;
        KegDispensers = kegDispensers;
        ExitCell = exitCell;
        Occupants = occupants;
        State = state;
    }
}