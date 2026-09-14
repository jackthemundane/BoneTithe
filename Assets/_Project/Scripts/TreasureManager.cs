using System;
using System.Collections.Generic;
using UnityEngine;

public class TreasureManager : MonoBehaviour
{
    [SerializeField] private GameObject treasurePrefab;

    private Dictionary<Vector2Int, GameObject> treasures = new Dictionary<Vector2Int, GameObject>();

    public event Action OnTreasureCollected;

    public int TotalCount { get; private set; }
    public int CollectedCount { get; private set; }

    public void Spawn(LevelData level)
    {
        for (int y = 0; y < level.Grid.Height; y++)
        {
            for (int x = 0; x < level.Grid.Width; x++)
            {
                Vector2Int cell = new Vector2Int(x, y);

                if (!level.Grid.IsWalkable(cell))
                    continue;
                
                  if (level.Grid.GetCellType(cell) == CellType.KegShed)
                    continue;

                if (level.TreasurePositions.Contains(cell))
                    continue;

                if (level.KegPositions.Contains(cell))
                    continue;

                Vector3 position = level.Grid.GridToWorld(cell) + Vector3.up * 0.5f;
                GameObject treasure = Instantiate(treasurePrefab, position, treasurePrefab.transform.rotation, transform);
                treasure.name = $"Bone_{cell.x}_{cell.y}";

                treasures[cell] = treasure;
            }
        }

        TotalCount = treasures.Count;
    }

    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        treasures.Clear();

        TotalCount = 0;
        CollectedCount = 0;
    }

    public bool TryCollect(Vector2Int cell)
    {
        if (!treasures.TryGetValue(cell, out GameObject treasure))
            return false;

        Destroy(treasure);
        treasures.Remove(cell);
        CollectedCount++;

        OnTreasureCollected?.Invoke();

        return true;
    }
}