using UnityEngine;
using Unity.Cinemachine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextAsset levelFile;
    [SerializeField] private MazeBuilder builder;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Vector2Int playerStartCell = new Vector2Int(1, 1);
    [SerializeField] private CinemachineCamera followCamera;
    [SerializeField] private TreasureManager treasureManager;

    private LevelData level;

    void Start()
    {
        level = MazeLoader.Load(levelFile);
        builder.Build(level.Grid);
        treasureManager.Spawn(level);

        SpawnPlayer();
    }

    private void SpawnPlayer()
    {
        Vector2Int startCell = level.PlayerStart;
        Vector3 startPosition = level.Grid.GridToWorld(startCell);

        GameObject player = Instantiate(playerPrefab, startPosition, Quaternion.identity);

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        movement.Initialize(level.Grid, startCell, treasureManager, builder, level.ExitCell);

        followCamera.Follow = player.transform;
    }
}