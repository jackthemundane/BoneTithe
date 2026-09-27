using UnityEngine;
using System.Collections.Generic;

public class GameContext
{
    public MazeGrid Grid { get; }
    public MazeBuilder Builder { get; }
    public BoneManager Bones { get; }
    public AuraPickupManager AuraPickups { get; }
    public Vector2Int ExitCell { get; }
    public OccupantGrid Occupants { get; }
    public GameState State { get; }
    public CryptManager Crypts { get; }
    public HashSet<Vector2Int> KegCells { get; } = new HashSet<Vector2Int>();

    public GameContext(
        MazeGrid grid,
        MazeBuilder builder,
        BoneManager bone,
        AuraPickupManager auraPickups,
        Vector2Int exitCell,
        OccupantGrid occupants,
        CryptManager crypts,
        GameState state)
    {
        Grid = grid;
        Builder = builder;
        Bones = bone;
        AuraPickups = auraPickups;
        ExitCell = exitCell;
        Occupants = occupants;
        Crypts = crypts;
        State = state;
    }
}