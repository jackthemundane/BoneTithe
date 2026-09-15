using UnityEngine;

public class PlacedKeg : MonoBehaviour
{
    [SerializeField] private float fuseDuration = 3f;

    private GameContext context;
    private Vector2Int cell;
    private float timer;
    private bool hasExploded;
    private Transform playerTransform;

    private static readonly Vector2Int[] BlastOffsets =
    {
        Vector2Int.zero,
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    public void Initialize(GameContext gameContext, Vector2Int startCell, Transform player)
    {
        context = gameContext;
        cell = startCell;
        playerTransform = player;
        timer = fuseDuration;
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

        foreach (Vector2Int offset in BlastOffsets)
            ResolveCell(cell + offset);

        Destroy(gameObject);
    }

    private void ResolveCell(Vector2Int target)
    {
        if (!context.Grid.InBounds(target))
            return;

        if (context.Grid.IsPerimeter(target))
            return;

        CellType type = context.Grid.GetCellType(target);

        if (type == CellType.Crypt)
            context.Crypts.DestroyCryptAt(target);

        if (type == CellType.Wall || type == CellType.Crypt)
        {
            context.Grid.SetCellType(target, CellType.Rubble);
            context.Builder.ReplaceTile(target);
        }

        KillEnemyAt(target);

        if (context.Grid.WorldToGrid(playerTransform.position) == target)
            context.State.LoseLife();
    }

    private void KillEnemyAt(Vector2Int target)
    {
        EnemyMovement[] enemies = FindObjectsByType<EnemyMovement>();

        Debug.Log($"Blast cell {target}: found {enemies.Length} enemies");

        foreach (EnemyMovement enemy in enemies)
        {
            Debug.Log($"  enemy at {enemy.CurrentCell}");

            if (enemy.CurrentCell == target)
                enemy.Die();
        }
    }
}