using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TileVisuals", menuName = "Bone Tithe/Tile Visuals")]
public class TileVisuals : ScriptableObject
{
    [System.Serializable]
    public struct TileEntry
    {
        public CellType cellType;
        public GameObject prefab;
    }

    [SerializeField] private TileEntry[] entries;

    private Dictionary<CellType, GameObject> lookup;

    public void Initialize()
    {
        lookup = new Dictionary<CellType, GameObject>();

        foreach (TileEntry entry in entries)
        {
            if (entry.prefab == null)
            {
                Debug.LogWarning($"No prefab assigned for {entry.cellType}");
                continue;
            }

            lookup[entry.cellType] = entry.prefab;
        }
    }

    public GameObject GetPrefab(CellType type)
    {
        if (lookup == null)
        {
            Debug.LogError("TileVisuals.Initialize() was never called.");
            return null;
        }

        if (lookup.TryGetValue(type, out GameObject prefab))
            return prefab;

        Debug.LogWarning($"No prefab mapped for {type}");
        return null;
    }
}