using System.Collections.Generic;
using UnityEngine;

public class LevelData
{
    public Vector2Int ExitCell { get; private set; }
    private readonly Vector2Int[] battleStarts = new Vector2Int[2];

    public MazeGrid Grid { get; private set; }
    public Vector2Int PlayerStart { get; private set; }
    public List<Vector2Int> AuraPositions { get; private set; }
    public List<Vector2Int> CryptPositions { get; private set; }
    public List<Vector2Int> ZombiePositions { get; private set; }
    public List<Vector2Int> KegPositions { get; private set; }

    public LevelData(MazeGrid grid)
    {
        Grid = grid;
        AuraPositions = new List<Vector2Int>();
        CryptPositions = new List<Vector2Int>();
        ZombiePositions = new List<Vector2Int>();
        KegPositions = new List<Vector2Int>();

        PlayerStart = Vector2Int.one;
    }

    public Vector2Int GetBattleStart(int playerIndex)
    {
        return battleStarts[playerIndex];
    }

    public void SetBattleStart(int playerIndex, Vector2Int cell)
    {
        battleStarts[playerIndex] = cell;
    }

    public void SetPlayerStart(Vector2Int cell)
    {
        PlayerStart = cell;
    }

    public void AddAura(Vector2Int cell)
    {
        AuraPositions.Add(cell);
    }

    public void AddCrypt(Vector2Int cell)
    {
        CryptPositions.Add(cell);
    }

    public void AddZombie(Vector2Int cell)
    {
        ZombiePositions.Add(cell);
    }

    public void AddKeg(Vector2Int cell)
    {
        KegPositions.Add(cell);
    }

    public void SetExit(Vector2Int cell)
    {
        ExitCell = cell;
    }
}