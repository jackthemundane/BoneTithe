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
    [SerializeField] private CryptManager cryptManager;
    [SerializeField] private HudController hud;

    private LevelData level;
    private GameContext context;

    void Start()
    {
        level = MazeLoader.Load(levelFile);
        builder.Build(level.Grid);
        treasureManager.Spawn(level);

        context = new GameContext(level.Grid, builder, treasureManager, level.ExitCell);

        hud.Initialize(context);
        cryptManager.Initialize(context, level);

        SpawnPlayer();
    }

    private void SpawnPlayer()
    {
        Vector2Int startCell = level.PlayerStart;
        Vector3 startPosition = level.Grid.GridToWorld(startCell);

        GameObject player = Instantiate(playerPrefab, startPosition, Quaternion.identity);

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        movement.Initialize(context, startCell);

        followCamera.Follow = player.transform;
    }
}