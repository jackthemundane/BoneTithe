using System.Collections.Generic;
using UnityEngine;

public class BonePileManager : MonoBehaviour
{
    [SerializeField] private GameObject pilePrefab;

    private class Pile
    {
        public int Value;
        public GameObject Visual;
    }

    private readonly Dictionary<Vector2Int, Pile> piles = new Dictionary<Vector2Int, Pile>();
    private MazeGrid grid;

    public void Initialize(MazeGrid mazeGrid)
    {
        grid = mazeGrid;
    }

    public void Drop(Vector2Int cell, int value)
    {
        if (piles.TryGetValue(cell, out Pile existing))
        {
            existing.Value += value;
            return;
        }

        Vector3 position = grid.GridToWorld(cell) + Vector3.up * 0.5f;
        GameObject visual = Instantiate(pilePrefab, position, pilePrefab.transform.rotation, transform);
        visual.name = $"BonePile_{cell.x}_{cell.y}";

        piles[cell] = new Pile { Value = value, Visual = visual };
    }

    public bool TryCollect(Vector2Int cell, out int value)
    {
        value = 0;

        if (!piles.TryGetValue(cell, out Pile pile))
        {
            return false;
        }

        value = pile.Value;
        Destroy(pile.Visual);
        piles.Remove(cell);

        return true;
    }
}