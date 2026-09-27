using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private bool continuousMovement = true;
    [SerializeField] private float turnSpeed = 720f;
    [SerializeField] private GameObject placedKegPrefab;
    [SerializeField] private Transform kegParent;
    [SerializeField] private AnimationClip dieClip;
    [SerializeField, Range(0, 2)] private int kegDropOffset = 0;

    private Vector2Int currentCell;
    private Vector2Int targetCell;
    private bool isMoving;
    private GameContext context;
    private Vector2Int currentDirection = Vector2Int.zero;
    private Vector2Int queuedDirection = Vector2Int.zero;
    private Animator animator;
    private IPlayerInput inputSource = new DefaultPlayerInput();
    public event System.Action OnCollectedBone;
    private bool unlimitedKegs;
    private PlacedKeg activeKeg;
    public event System.Action<PlayerMovement> OnBlasted;
    public event System.Action<Vector2Int> OnArrived;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Initialize(GameContext gameContext, Vector2Int startCell)
    {
        context = gameContext;
        currentCell = startCell;
        targetCell = startCell;
        transform.position = context.Grid.GridToWorld(startCell);
        context.Occupants.Set(startCell, OccupantType.Player);
    }

    public float PlayDeath()
    {
        if (animator == null || dieClip == null)
            return 0f;

        animator.SetTrigger("Die");

        return dieClip.length;
    }

    void Update()
    {
        if (context == null)
            return;

        if (!context.State.IsReady)
            return;

        if (context.State.IsPaused)
        {
            return;
        }

        if (isMoving)
            ContinueMove();

        if (!isMoving)
            TryStartMove();

        FaceMoveDirection();

        TryDropKeg();

        if (animator != null)
        {
            animator.SetFloat("Speed", isMoving ? 1f : 0f, 0.05f, Time.deltaTime);
            animator.SetBool("Carrying", context.State.HasKeg);
        }
    }

    private void TryStartMove()
    {
        Vector2Int input = inputSource.ReadDirection();

        if (!continuousMovement)
        {
            if (input == Vector2Int.zero)
            {
                return;
            }

            if (TryMove(input))
            {
                currentDirection = input;
            }

            return;
        }

        // Continuous: remember the last input as a pending turn
        if (input != Vector2Int.zero)
            queuedDirection = input;

        // Prefer the queued turn if it's valid
        if (queuedDirection != Vector2Int.zero && TryMove(queuedDirection))
        {
            currentDirection = queuedDirection;
            queuedDirection = Vector2Int.zero;
            return;
        }

        // Otherwise keep going the way we were
        if (currentDirection != Vector2Int.zero && TryMove(currentDirection))
        {
            return;
        }

        // Blocked both ways — stop
        currentDirection = Vector2Int.zero;
    }

    private bool TryMove(Vector2Int direction)
    {
        Vector2Int desired = currentCell + direction;

        if (!context.Grid.IsWalkable(desired))
        {
            return false;
        }

        if (context.KegCells.Contains(desired))
        {
            return false;
        }

        targetCell = desired;
        isMoving = true;
        return true;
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

            OnArrive();

            context.Occupants.Set(currentCell, OccupantType.Player);
        }
    }

    private void FaceMoveDirection()
    {
        if (currentDirection == Vector2Int.zero)
            return;

        // Grid y maps to world z
        Vector3 look = new Vector3(currentDirection.x, 0f, currentDirection.y);

        Quaternion targetRotation = Quaternion.LookRotation(look);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime);
    }

    private void OnArrive()
    {
        OnArrived?.Invoke(currentCell);

        if (context.Bones.TryCollect(currentCell))
        {
            OnCollectedBone?.Invoke();
            AudioManager.Instance.PlayBonePickup();

            if (context.Bones.CollectedCount >= context.Bones.TotalCount)
            {
                context.Grid.SetCellType(context.ExitCell, CellType.ExitOpen);
                context.Builder.ReplaceTile(context.ExitCell);

                AudioManager.Instance.PlayGateUnlock();
                context.State.UnlockGate();
            }
        }

        if (context.AuraPickups.TryCollect(currentCell))
            context.State.ActivateAura();

        if (context.Grid.GetCellType(currentCell) == CellType.KegShed)
            context.State.TakeKeg();

        if (context.Grid.GetCellType(currentCell) == CellType.ExitOpen)
        {
            context.State.CompleteLevel();
        }
    }

    private void TryDropKeg()
    {
        if (!CanDropKeg())
        {
            return;
        }

        if (!inputSource.WasDropPressed())
        {
            return;
        }

        Vector2Int dropCell = ResolveDropCell();

        if (context.KegCells.Contains(dropCell))
        {
            return;
        }

        Vector3 position = context.Grid.GridToWorld(dropCell);

        GameObject keg = Instantiate(placedKegPrefab, position, placedKegPrefab.transform.rotation, kegParent);
        keg.name = $"PlacedKeg_{dropCell.x}_{dropCell.y}";

        PlacedKeg placed = keg.GetComponent<PlacedKeg>();
        placed.Initialize(context, dropCell, this);

        activeKeg = placed;

        if (!unlimitedKegs)
        {
            context.State.SpendKeg();
        }
    }

    private Vector2Int ResolveDropCell()
    {
        // While moving, currentCell is the cell we left — targetCell is where the body actually is
        Vector2Int baseCell = isMoving ? targetCell : currentCell;

        for (int offset = kegDropOffset; offset > 0; offset--)
        {
            Vector2Int candidate = baseCell + currentDirection * offset;

            if (context.Grid.IsWalkable(candidate))
                return candidate;
        }

        return baseCell;
    }

    public void SetKegParent(Transform parent)
    {
        kegParent = parent;
    }

    public void SetInput(IPlayerInput source)
    {
        inputSource = source;
    }

    void OnDestroy()
    {
        if (context == null)
            return;

        context.Occupants.Clear(currentCell);
        context.Occupants.Clear(targetCell);
    }

    public void EnableUnlimitedKegs()
    {
        unlimitedKegs = true;
    }

    private bool CanDropKeg()
    {
        if (activeKeg != null)
        {
            return false;
        }

        return unlimitedKegs || context.State.HasKeg;
    }

    public void Blast(PlayerMovement kegOwner)
    {
        OnBlasted?.Invoke(kegOwner);
    }
}