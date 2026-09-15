using UnityEngine;

public class PlacedKeg : MonoBehaviour
{
    [SerializeField] private float fuseDuration = 3f;

    private GameContext context;
    private Vector2Int cell;
    private float timer;
    private bool hasExploded;

    private static readonly Vector2Int[] BlastOffsets =
    {
        Vector2Int.zero,
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    public void Initialize(GameContext gameContext, Vector2Int startCell)
    {
        context = gameContext;
        cell = startCell;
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

        if (type == CellType.Wall || type == CellType.Crypt)
        {
            context.Grid.SetCellType(target, CellType.Rubble);
            context.Builder.ReplaceTile(target);
        }
    }
}