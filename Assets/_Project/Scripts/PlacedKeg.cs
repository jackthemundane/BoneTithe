using UnityEngine;

public class PlacedKeg : MonoBehaviour
{
    [SerializeField] private float fuseDuration = 3f;
    [SerializeField] private GameObject explosionVFXPrefab;
    [SerializeField] private float explosionVFXLifetime = 2f;

    private GameContext context;
    private Vector2Int cell;
    private float timer;
    private bool hasExploded;
    private PlayerMovement owner;

    private static readonly Vector2Int[] BlastOffsets =
    {
        Vector2Int.zero,
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    public void Initialize(GameContext gameContext, Vector2Int startCell, PlayerMovement kegOwner)
    {
        context = gameContext;
        cell = startCell;
        owner = kegOwner;
        timer = fuseDuration;

        context.KegCells.Add(cell);
    }

    void Update()
    {
        if (context == null || hasExploded)
            return;

        if (!context.State.IsReady)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
            Explode();
    }

    private void Explode()
    {
        hasExploded = true;

        AudioManager.Instance.PlayKegExplode();

        EnemyMovement[] enemies = FindObjectsByType<EnemyMovement>();
        PlayerMovement[] players = FindObjectsByType<PlayerMovement>();

        foreach (Vector2Int offset in BlastOffsets)
        {
            ResolveCell(cell + offset, enemies, players);
        }
        Destroy(gameObject);
    }

    private void ResolveCell(Vector2Int target, EnemyMovement[] enemies, PlayerMovement[] players)
    {
        if (!context.Grid.InBounds(target))
            return;

        if (context.Grid.IsPerimeter(target))
            return;

        SpawnExplosionVFX(target);

        CellType type = context.Grid.GetCellType(target);

        if (type == CellType.Crypt)
            context.Crypts.DestroyCryptAt(target);

        if (type == CellType.Wall || type == CellType.Crypt)
        {
            context.Grid.SetCellType(target, CellType.Rubble);
            context.Builder.ReplaceTile(target);
        }

        KillEnemyAt(target, enemies);

        KillEnemyAt(target, enemies);
        BlastPlayersAt(target, players);
    }

    private void SpawnExplosionVFX(Vector2Int target)
    {
        if (explosionVFXPrefab == null)
            return;

        Vector3 position = context.Grid.GridToWorld(target) + Vector3.up * 0.5f;

        GameObject vfx = Instantiate(
            explosionVFXPrefab,
            position,
            explosionVFXPrefab.transform.rotation,
            transform.parent);

        Destroy(vfx, explosionVFXLifetime);
    }

    private void KillEnemyAt(Vector2Int target, EnemyMovement[] enemies)
    {
        foreach (EnemyMovement enemy in enemies)
            if (enemy.CurrentCell == target)
                enemy.Die();
    }

    void OnDestroy()
    {
        if (context == null)
        {
            return;
        }

        context.KegCells.Remove(cell);
    }

    private void BlastPlayersAt(Vector2Int target, PlayerMovement[] players)
    {
        foreach (PlayerMovement player in players)
        {
            if (context.Grid.WorldToGrid(player.transform.position) == target)
            {
                player.Blast(owner);
            }
        }
    }
}