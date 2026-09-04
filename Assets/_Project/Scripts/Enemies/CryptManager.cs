using System.Collections.Generic;
using UnityEngine;

public class CryptManager : MonoBehaviour
{
    [SerializeField] private GameObject zombiePrefab;
    [SerializeField] private float spawnInterval = 8f;
    [SerializeField] private int maxZombiesPerCrypt = 2;

    private readonly List<Crypt> crypts = new List<Crypt>();
    private GameContext context;

    private static readonly Vector2Int[] Neighbours =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    public void Initialize(GameContext gameContext, LevelData level)
    {
        context = gameContext;

        foreach (Vector2Int cell in level.CryptPositions)
            crypts.Add(new Crypt(cell));
    }

    void Update()
    {
        if (context == null)
            return;

        foreach (Crypt crypt in crypts)
        {
            if (crypt.Tick(Time.deltaTime, spawnInterval, maxZombiesPerCrypt))
                TrySpawn(crypt);
        }
    }

    private void TrySpawn(Crypt crypt)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();

        foreach (Vector2Int offset in Neighbours)
        {
            Vector2Int neighbour = crypt.Cell + offset;

            if (context.Grid.IsWalkable(neighbour))
                candidates.Add(neighbour);
        }

        if (candidates.Count == 0)
            return;

        Vector2Int spawnCell = candidates[Random.Range(0, candidates.Count)];

        Vector3 position = context.Grid.GridToWorld(spawnCell);
        GameObject zombie = Instantiate(zombiePrefab, position, Quaternion.identity, transform);
        zombie.name = $"Zombie_{spawnCell.x}_{spawnCell.y}";

        crypt.LivingZombies++;
    }
}