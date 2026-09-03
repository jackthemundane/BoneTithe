using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    
    private Vector2Int currentCell;
    private Vector2Int targetCell;
    private bool isMoving;
    private GameContext context;

    public void Initialize(GameContext gameContext, Vector2Int startCell)
    {
        context = gameContext;
        currentCell = startCell;
        targetCell = startCell;
        transform.position = context.Grid.GridToWorld(startCell);
    }

    void Update()
    {
        if (context == null)
            return;

        if (isMoving)
            ContinueMove();
        else
            TryStartMove();
    }

    private void TryStartMove()
    {
        Vector2Int direction = ReadInput();

        if (direction == Vector2Int.zero)
            return;

        Vector2Int desired = currentCell + direction;

        if (!context.Grid.IsWalkable(desired))
            return;

        targetCell = desired;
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
            currentCell = targetCell;
            isMoving = false;

            OnArrive();
        }
    }

    private Vector2Int ReadInput()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return Vector2Int.zero;

        if (kb.wKey.isPressed) return Vector2Int.up;
        if (kb.sKey.isPressed) return Vector2Int.down;
        if (kb.aKey.isPressed) return Vector2Int.left;
        if (kb.dKey.isPressed) return Vector2Int.right;

        return Vector2Int.zero;
    }

    private void OnArrive()
    {
        if (context.Treasure.TryCollect(currentCell))
        {
            Debug.Log($"Collected! {context.Treasure.CollectedCount} / {context.Treasure.TotalCount}");

            if (context.Treasure.CollectedCount >= context.Treasure.TotalCount)
            {
                context.Grid.SetCellType(context.ExitCell, CellType.ExitOpen);
                context.Builder.ReplaceTile(context.ExitCell);
            }
        }

        if (context.Grid.GetCellType(currentCell) == CellType.ExitOpen)
        {
            Debug.Log("Level complete!");
        }
    }
}