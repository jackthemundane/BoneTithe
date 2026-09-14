using System.Collections.Generic;
using UnityEngine;

public class KegDispenserManager : MonoBehaviour
{
    [SerializeField] private GameObject dispenserPrefab;

    private readonly HashSet<Vector2Int> dispensers = new HashSet<Vector2Int>();

    public void Spawn(LevelData level)
    {
        foreach (Vector2Int cell in level.KegPositions)
        {
            Vector3 position = level.Grid.GridToWorld(cell);
            GameObject dispenser = Instantiate(dispenserPrefab, position, dispenserPrefab.transform.rotation, transform);
            dispenser.name = $"Keg_{cell.x}_{cell.y}";

            dispensers.Add(cell);
        }
    }

    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        dispensers.Clear();
    }

    public bool IsDispenser(Vector2Int cell)
    {
        return dispensers.Contains(cell);
    }
}