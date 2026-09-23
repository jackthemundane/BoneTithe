using System;
using System.Collections.Generic;
using UnityEngine;

public class BoneManager : MonoBehaviour
{
    [SerializeField] private GameObject bonePrefab;

    private Dictionary<Vector2Int, GameObject> bones = new Dictionary<Vector2Int, GameObject>();

    public event Action OnBoneCollected;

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

                if (level.AuraPositions.Contains(cell))
                    continue;

                if (level.KegPositions.Contains(cell))
                    continue;

                Vector3 position = level.Grid.GridToWorld(cell) + Vector3.up * 0.5f;
                GameObject bone = Instantiate(bonePrefab, position, bonePrefab.transform.rotation, transform);
                bone.name = $"Bone_{cell.x}_{cell.y}";

                bones[cell] = bone;
            }
        }

        TotalCount = bones.Count;
    }

    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        bones.Clear();

        TotalCount = 0;
        CollectedCount = 0;
    }

    public bool TryCollect(Vector2Int cell)
    {
        if (!bones.TryGetValue(cell, out GameObject bone))
            return false;

        Destroy(bone);
        bones.Remove(cell);
        CollectedCount++;

        OnBoneCollected?.Invoke();

        return true;
    }
}