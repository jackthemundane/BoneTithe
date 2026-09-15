using UnityEngine;

public class MazeGrid
{
    private CellType[,] cells;
    private float cellSize;

    public int Width { get; private set; }
    public int Height { get; private set; }

    public MazeGrid(int width, int height, float cellSize = 1f)
    {
        Width = width;
        Height = height;
        this.cellSize = cellSize;
        cells = new CellType[width, height];
    }

    public bool InBounds(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < Width
            && cell.y >= 0 && cell.y < Height;
    }

    public bool IsPerimeter(Vector2Int cell)
    {
        return cell.x == 0
            || cell.y == 0
            || cell.x == Width - 1
            || cell.y == Height - 1;
    }

    public CellType GetCellType(Vector2Int cell)
    {
        if (!InBounds(cell))
            return CellType.Wall;

        return cells[cell.x, cell.y];
    }

    public void SetCellType(Vector2Int cell, CellType type)
    {
        if (!InBounds(cell))
        {
            Debug.LogWarning($"SetCellType called with out-of-bounds cell {cell}");
            return;
        }

        cells[cell.x, cell.y] = type;
    }

    public bool IsWalkable(Vector2Int cell)
    {
        switch (GetCellType(cell))
        {
            case CellType.Wall:
            case CellType.Crypt:
            case CellType.Exit:
                return false;
            default:
                return true;
        }
    }

    public bool IsWalkableByEnemy(Vector2Int cell)
    {
        if (GetCellType(cell) == CellType.KegShed)
            return false;

        return IsWalkable(cell);
    }

    public Vector3 GridToWorld(Vector2Int cell)
    {
        return new Vector3(cell.x * cellSize, 0f, cell.y * cellSize);
    }

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        return new Vector2Int(
            Mathf.RoundToInt(worldPosition.x / cellSize),
            Mathf.RoundToInt(worldPosition.z / cellSize)
        );
    }
}

