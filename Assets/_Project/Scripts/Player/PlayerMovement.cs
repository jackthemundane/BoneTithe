using UnityEngine;
using UnityEngine.InputSystem;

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

    public void ResetToStart(Vector2Int startCell)
    {

        context.Occupants.Clear(currentCell);
        context.Occupants.Clear(targetCell);

        currentCell = startCell;
        targetCell = startCell;
        isMoving = false;

        currentDirection = Vector2Int.zero;
        queuedDirection = Vector2Int.zero;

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
        Vector2Int input = ReadInput();

        if (!continuousMovement)
        {
            if (input == Vector2Int.zero)
                return;

            if (TryMove(input))
                currentDirection = input;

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
            return;

        // Blocked both ways — stop
        currentDirection = Vector2Int.zero;
    }

    private bool TryMove(Vector2Int direction)
    {
        Vector2Int desired = currentCell + direction;

        if (!context.Grid.IsWalkable(desired))
            return false;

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

    private Vector2Int ReadInput()
    {
        Vector2Int fromKeyboard = ReadKeyboard();
        if (fromKeyboard != Vector2Int.zero)
            return fromKeyboard;

        return ReadGamepad();
    }

    private Vector2Int ReadKeyboard()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return Vector2Int.zero;

        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) return Vector2Int.up;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) return Vector2Int.down;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) return Vector2Int.left;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) return Vector2Int.right;

        return Vector2Int.zero;
    }

    private Vector2Int ReadGamepad()
    {
        Gamepad pad = Gamepad.current;
        if (pad == null) return Vector2Int.zero;

        // D-pad first — it's already discrete, which suits a grid
        if (pad.dpad.up.isPressed) return Vector2Int.up;
        if (pad.dpad.down.isPressed) return Vector2Int.down;
        if (pad.dpad.left.isPressed) return Vector2Int.left;
        if (pad.dpad.right.isPressed) return Vector2Int.right;

        // Left stick, with a deadzone and a dominant-axis rule
        Vector2 stick = pad.leftStick.ReadValue();

        if (stick.magnitude < 0.4f)
            return Vector2Int.zero;

        if (Mathf.Abs(stick.x) > Mathf.Abs(stick.y))
            return stick.x > 0 ? Vector2Int.right : Vector2Int.left;

        return stick.y > 0 ? Vector2Int.up : Vector2Int.down;
    }

    private void OnArrive()
    {
        if (context.Treasure.TryCollect(currentCell))
        {
            AudioManager.Instance.PlayBonePickup();

            if (context.Treasure.CollectedCount >= context.Treasure.TotalCount)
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
        if (!context.State.IsReady)
        {
            return;
        }

        if (!context.State.HasKeg)
            return;

        if (!WasDropPressed())
            return;

        Vector2Int dropCell = ResolveDropCell();

        Vector3 position = context.Grid.GridToWorld(dropCell);

        GameObject keg = Instantiate(placedKegPrefab, position, placedKegPrefab.transform.rotation, kegParent);
        keg.name = $"PlacedKeg_{dropCell.x}_{dropCell.y}";

        PlacedKeg placed = keg.GetComponent<PlacedKeg>();
        placed.Initialize(context, dropCell, transform);

        context.State.SpendKeg();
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

    private bool WasDropPressed()
    {
        Keyboard kb = Keyboard.current;

        if (kb != null && kb.spaceKey.wasPressedThisFrame)
            return true;

        Gamepad pad = Gamepad.current;

        return pad != null && pad.buttonSouth.wasPressedThisFrame;
    }

    void OnDestroy()
    {
        if (context == null)
            return;

        context.Occupants.Clear(currentCell);
        context.Occupants.Clear(targetCell);
    }
}