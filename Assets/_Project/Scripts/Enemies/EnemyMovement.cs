using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private EnemyBehaviour behaviour = EnemyBehaviour.Chase;
    [SerializeField] private EnemyBehaviour huntBehaviour = EnemyBehaviour.Chase;
    [SerializeField] private float turnSpeed = 360f;
    [SerializeField] private float pauseChance = 0.4f;
    [SerializeField] private Vector2 pauseDuration = new Vector2(0.3f, 0.8f);
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float sightRange = 5f;
    [SerializeField] private float loseSightRange = 7f;
    [SerializeField] private float closeRange = 2f;
    [SerializeField] private float contactRadius = 0.6f;
    [SerializeField] private int pointsForKill = 200;
    [SerializeField] private int leadDistance = 3;
    [SerializeField] private float fleeSpeed = 2f;
    [SerializeField] private GameObject frightenedSweatVFX;

    private GameContext context;
    private Transform target;
    private ITargetingStrategy targeting;
    private Animator animator;
    private Vector2Int currentCell;
    private Vector2Int targetCell;
    private bool isMoving;
    private float pauseTimer;
    private bool isChasing;
    private ITargetingStrategy chaseStrategy;
    public System.Action OnDeath;
    private bool isDead;
    private bool isClose;
    private ITargetingStrategy directChase;
    private ITargetingStrategy fleeStrategy;
    public Vector2Int CurrentCell => currentCell;

    public void Initialize(GameContext gameContext, Vector2Int startCell, Transform chaseTarget)
    {
        context = gameContext;
        target = chaseTarget;

        targeting = CreateStrategy(behaviour);
        chaseStrategy = CreateStrategy(huntBehaviour);

        directChase = new ChaseTargeting();
        fleeStrategy = new FleeTargeting();

        currentCell = startCell;
        targetCell = startCell;
        transform.position = context.Grid.GridToWorld(startCell);

        context.Occupants.Set(startCell, OccupantType.Enemy);
    }

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (isDead)
            return;

        if (context == null || target == null)
            return;

        if (!context.State.IsReady)
            return;

        UpdateChaseState();
        CheckContact();

        if (isMoving)
        {
            ContinueMove();
        }
        else if (pauseTimer > 0f)
        {
            pauseTimer -= Time.deltaTime;
        }
        else
        {
            ChooseNextCell();
        }

        FaceStepDirection();

        if (animator != null)
        {
            animator.SetFloat("Speed", isMoving ? 1f : 0f);
            animator.SetBool("Chasing", isChasing);
        }

        if (frightenedSweatVFX != null)
            frightenedSweatVFX.SetActive(context.State.AuraActive);
    }

    private void ChooseNextCell()
    {
        Vector2Int playerCell = context.Grid.WorldToGrid(target.position);

        ITargetingStrategy active;

        if (context.State.AuraActive)
            active = fleeStrategy;
        else if (isClose)
            active = directChase;
        else if (isChasing)
            active = chaseStrategy;
        else
            active = targeting;

        Vector2Int next = active.ChooseNextCell(currentCell, playerCell, context);

        if (next == currentCell)
            return;

        // ── new ── another enemy already holds or is entering that cell
        if (!context.Occupants.IsFreeForEnemy(next))
            return;

        // Reserve the destination before we start moving into it
        context.Occupants.Set(next, OccupantType.Enemy);

        targetCell = next;
        isMoving = true;
    }

    private void UpdateChaseState()
    {
        Vector2Int playerCell = context.Grid.WorldToGrid(target.position);
        float distance = Vector2Int.Distance(currentCell, playerCell);

        if (context.Grid.GetCellType(playerCell) == CellType.KegShed)
        {
            isChasing = false;
            isClose = false;
            return;
        }

        if (isChasing)
        {
            // Already chasing — only give up beyond the wider range
            if (distance > loseSightRange)
                isChasing = false;
        }
        else
        {
            if (distance <= sightRange)
                isChasing = true;
        }

        isClose = distance <= closeRange;
    }

    private void CheckContact()
    {
        if (context.State.IsDying)
            return;

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance > contactRadius)
            return;

        if (context.State.AuraActive)
            Die();
        else
            context.State.LoseLife();
    }

    private void ContinueMove()
    {
        Vector3 targetPosition = context.Grid.GridToWorld(targetCell);

        float speed = context.State.AuraActive ? fleeSpeed : (isChasing ? chaseSpeed : moveSpeed);

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        if (transform.position == targetPosition)
        {
            context.Occupants.Clear(currentCell);
            currentCell = targetCell;
            isMoving = false;

            if (!isChasing && Random.value < pauseChance)
                pauseTimer = Random.Range(pauseDuration.x, pauseDuration.y);
        }
    }

    private ITargetingStrategy CreateStrategy(EnemyBehaviour type)
    {
        switch (type)
        {
            case EnemyBehaviour.Wander:
                return new WanderTargeting();
            case EnemyBehaviour.Intercept:
                return new InterceptTargeting(leadDistance);
            default:
                return new ChaseTargeting();
        }
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;

        AudioManager.Instance.PlayEnemyDeath();

        context.State.AddScore(pointsForKill);

        OnDeath?.Invoke();

        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (context == null)
            return;

        context.Occupants.Clear(currentCell);
        context.Occupants.Clear(targetCell);
    }

    private void FaceStepDirection()
    {
        Vector2Int step = targetCell - currentCell;

        if (step == Vector2Int.zero)
            return;

        // Grid y maps to world z
        Vector3 look = new Vector3(step.x, 0f, step.y);

        Quaternion targetRotation = Quaternion.LookRotation(look);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime);
    }

    void OnDrawGizmos()
    {
        if (context == null)
            return;

        if (!isMoving)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(transform.position + Vector3.up, Vector3.one * 0.6f);
        }

        InterceptTargeting intercept = (isChasing ? chaseStrategy : targeting) as InterceptTargeting;

        if (intercept == null)
            return;

        Vector3 goalPosition = context.Grid.GridToWorld(intercept.LastGoal);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(goalPosition + Vector3.up * 0.5f, 0.4f);
        Gizmos.DrawLine(transform.position + Vector3.up * 0.5f, goalPosition + Vector3.up * 0.5f);
    }
}