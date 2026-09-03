using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private TreasureManager treasureManager;

    private MazeGrid maze;
    private Vector2Int currentCell;
    private Vector2Int targetCell;
    private bool isMoving;
    private MazeBuilder builder;
    private Vector2Int exitCell;

    public void Initialize(MazeGrid grid, Vector2Int startCell, TreasureManager treasure,
                           MazeBuilder mazeBuilder, Vector2Int exit)
    {
        maze = grid;
        treasureManager = treasure;
        builder = mazeBuilder;
        exitCell = exit;

        currentCell = startCell;
        targetCell = startCell;
        transform.position = maze.GridToWorld(startCell);
    }

    void Update()
    {
        if (maze == null)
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

        if (!maze.IsWalkable(desired))
            return;

        targetCell = desired;
        isMoving = true;
    }

    private void ContinueMove()
    {
        Vector3 targetPosition = maze.GridToWorld(targetCell);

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
        if (treasureManager != null && treasureManager.TryCollect(currentCell))
        {
            Debug.Log($"Collected! {treasureManager.CollectedCount} / {treasureManager.TotalCount}");

            if (treasureManager.CollectedCount >= treasureManager.TotalCount)
            {
                maze.SetCellType(exitCell, CellType.ExitOpen);
                builder.ReplaceTile(exitCell);
            }
        }

        if (maze.GetCellType(currentCell) == CellType.ExitOpen)
        {
            Debug.Log("Level complete!");
        }
    }
}