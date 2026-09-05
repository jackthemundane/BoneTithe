using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TileVisuals", menuName = "Bone Tithe/Tile Visuals")]
public class TileVisuals : ScriptableObject
{
    [System.Serializable]
    public struct TileEntry
    {
        public CellType cellType;
        public GameObject[] prefabs;
    }

    [SerializeField] private TileEntry[] entries;
    private Dictionary<CellType, GameObject[]> lookup;

    public void Initialize()
    {
        lookup = new Dictionary<CellType, GameObject[]>();

        foreach (TileEntry entry in entries)
        {
            if (entry.prefabs == null || entry.prefabs.Length == 0)
            {
                Debug.LogWarning($"No prefabs assigned for {entry.cellType}");
                continue;
            }

            lookup[entry.cellType] = entry.prefabs;
        }
    }

    public GameObject GetPrefab(CellType type)
    {
        if (lookup == null)
        {
            Debug.LogError("TileVisuals.Initialize() was never called.");
            return null;
        }

        if (!lookup.TryGetValue(type, out GameObject[] options))
        {
            Debug.LogWarning($"No prefab mapped for {type}");
            return null;
        }

        return options[Random.Range(0, options.Length)];
    }
}