using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class CryptManager : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxEnemiesPerCrypt = 2;
    [SerializeField] private float firstSpawnDelay = 8f;

    private readonly List<Crypt> crypts = new List<Crypt>();
    private GameContext context;
    private Transform playerTransform;

    private static readonly Vector2Int[] Neighbours =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    public void Initialize(GameContext gameContext, LevelData level, Transform player)
    {
        context = gameContext;
        playerTransform = player;

        foreach (Vector2Int cell in level.CryptPositions)
            crypts.Add(new Crypt(cell));
    }

    public void SetPlayer(Transform player)
    {
        playerTransform = player;
    }

    public void DestroyCryptAt(Vector2Int cell)
    {
        foreach (Crypt crypt in crypts)
            if (crypt.Cell == cell)
                crypt.Destroy();
    }

    public void ResetForRespawn()
    {
        // Remove every spawned enemy
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        foreach (Crypt crypt in crypts)
            crypt.ResetForRespawn();
    }

    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        crypts.Clear();

        context = null;
    }

    void Update()
    {
        if (context == null)
            return;

        if (!context.State.IsReady)
            return;

        foreach (Crypt crypt in crypts)
        {
            if (crypt.Tick(Time.deltaTime, firstSpawnDelay, spawnInterval, maxEnemiesPerCrypt))
                TrySpawn(crypt);
        }

        // TEMPORARY — cheat mode, hit k to aura
        if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        {
            if (context.State.AuraActive)
                context.State.EndAura();
            else
                context.State.ActivateAura();
        }

        // TEMPORARY — cheat mode, hit l to complete level
        if (Keyboard.current != null && Keyboard.current.lKey.wasPressedThisFrame)
            context.State.CompleteLevel();
    }

    private void TrySpawn(Crypt crypt)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();

        foreach (Vector2Int offset in Neighbours)
        {
            Vector2Int neighbour = crypt.Cell + offset;

            if (!context.Grid.IsWalkable(neighbour))
                continue;


            if (context.Occupants.Get(neighbour) != OccupantType.None)
                continue;

            candidates.Add(neighbour);
        }

        if (candidates.Count == 0)
            return;

        Vector2Int spawnCell = candidates[Random.Range(0, candidates.Count)];

        Vector3 position = context.Grid.GridToWorld(spawnCell);
        GameObject zombie = Instantiate(enemyPrefab, position, Quaternion.identity, transform);
        zombie.name = $"Zombie_{spawnCell.x}_{spawnCell.y}";

        EnemyMovement movement = zombie.GetComponent<EnemyMovement>();

        movement.Initialize(context, spawnCell, playerTransform);

        movement.OnDeath = () => crypt.LivingZombies--;

        crypt.LivingZombies++;
        AudioManager.Instance.PlayCryptSpawnAt(position);
    }
}