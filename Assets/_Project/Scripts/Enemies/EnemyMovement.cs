using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private EnemyBehaviour behaviour = EnemyBehaviour.Chase;

    private GameContext context;
    private Transform target;
    private ITargetingStrategy targeting;

    private Vector2Int currentCell;
    private Vector2Int targetCell;
    private bool isMoving;

    public void Initialize(GameContext gameContext, Vector2Int startCell, Transform chaseTarget)
    {
        context = gameContext;
        target = chaseTarget;

        targeting = CreateStrategy(behaviour);

        currentCell = startCell;
        targetCell = startCell;
        transform.position = context.Grid.GridToWorld(startCell);

        context.Occupants.Set(startCell, OccupantType.Enemy);
    }


    void Update()
    {
        if (context == null || target == null)
            return;

        if (isMoving)
            ContinueMove();
        else
            ChooseNextCell();
    }

    private void ChooseNextCell()
    {
        Vector2Int playerCell = context.Grid.WorldToGrid(target.position);

        Vector2Int next = targeting.ChooseNextCell(currentCell, playerCell, context);

        if (next == currentCell)
            return;

        // ── new ── another enemy already holds or is entering that cell
        if (!context.Occupants.IsFreeForEnemy(next))
            return;
        
        if (context.Occupants.Get(next) == OccupantType.Player)
        {
            context.State.LoseLife();
            return;
        }

        // Reserve the destination before we start moving into it
        context.Occupants.Set(next, OccupantType.Enemy);

        targetCell = next;
        isMoving = true;
    }

    private void ContinueMove()
    {
        Vector3 targetPosition = context.Grid.GridToWorld(targetCell);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime);

        if (transform.position == targetPosition)
        {
            context.Occupants.Clear(currentCell);
            currentCell = targetCell;
            isMoving = false;
        }
    }

    private ITargetingStrategy CreateStrategy(EnemyBehaviour type)
    {
        switch (type)
        {
            case EnemyBehaviour.Wander:
                return new WanderTargeting();
            default:
                return new ChaseTargeting();
        }
    }

    void OnDestroy()
    {
        if (context == null)
            return;

        context.Occupants.Clear(currentCell);
        context.Occupants.Clear(targetCell);
    }
}