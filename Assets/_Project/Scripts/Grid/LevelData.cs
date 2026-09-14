using System.Collections.Generic;
using UnityEngine;

public class LevelData
{
    public Vector2Int ExitCell { get; private set; }

    public MazeGrid Grid { get; private set; }
    public Vector2Int PlayerStart { get; private set; }
    public List<Vector2Int> TreasurePositions { get; private set; }
    public List<Vector2Int> CryptPositions { get; private set; }
    public List<Vector2Int> ZombiePositions { get; private set; }
    public List<Vector2Int> KegPositions { get; private set; }

    public LevelData(MazeGrid grid)
    {
        Grid = grid;
        TreasurePositions = new List<Vector2Int>();
        CryptPositions = new List<Vector2Int>();
        ZombiePositions = new List<Vector2Int>();
        KegPositions = new List<Vector2Int>();

        PlayerStart = Vector2Int.one;
    }

    public void SetPlayerStart(Vector2Int cell)
    {
        PlayerStart = cell;
    }

    public void AddTreasure(Vector2Int cell)
    {
        TreasurePositions.Add(cell);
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