using System.Collections.Generic;
using UnityEngine;

public class AuraPickupManager : MonoBehaviour
{
    [SerializeField] private GameObject pickupPrefab;

    private readonly Dictionary<Vector2Int, GameObject> pickups = new Dictionary<Vector2Int, GameObject>();

    public void Spawn(LevelData level)
    {
        foreach (Vector2Int cell in level.TreasurePositions)
        {
            Vector3 position = level.Grid.GridToWorld(cell) + Vector3.up * 0.5f;
            GameObject pickup = Instantiate(pickupPrefab, position, pickupPrefab.transform.rotation, transform);
            pickup.name = $"Aura_{cell.x}_{cell.y}";

            pickups[cell] = pickup;
        }
    }

    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        pickups.Clear();
    }

    public bool TryCollect(Vector2Int cell)
    {
        if (!pickups.TryGetValue(cell, out GameObject pickup))
            return false;

        Destroy(pickup);
        pickups.Remove(cell);

        return true;
    }
}