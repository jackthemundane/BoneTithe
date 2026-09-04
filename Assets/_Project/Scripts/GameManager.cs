using System.Collections;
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
    [SerializeField] private GameOverController gameOverController;
    [SerializeField] private PauseController pauseController;
    [SerializeField] private int startingLives = 3;
    [SerializeField] private float deathPauseDuration = 1.5f;
    [SerializeField] private int pointsPerTreasure = 100;

    private LevelData level;
    private GameContext context;
    private Transform playerTransform;
    private PlayerMovement playerMovement;

    void Start()
    {
        level = MazeLoader.Load(levelFile);
        builder.Build(level.Grid);
        treasureManager.Spawn(level);

        OccupantGrid occupants = new OccupantGrid(level.Grid.Width, level.Grid.Height);

        GameState state = new GameState(startingLives);

        context = new GameContext(level.Grid, builder, treasureManager, level.ExitCell, occupants, state);

        hud.Initialize(context);

        SpawnPlayer();
        cryptManager.Initialize(context, level, playerTransform);

        context.State.OnPlayerDied += HandlePlayerDied;
        treasureManager.OnTreasureCollected += HandleTreasureCollected;

        gameOverController.Initialize(context);

        pauseController.Initialize(context);
    }

    private void SpawnPlayer()
    {
        Vector2Int startCell = level.PlayerStart;
        Vector3 startPosition = level.Grid.GridToWorld(startCell);

        GameObject player = Instantiate(playerPrefab, startPosition, Quaternion.identity);

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        movement.Initialize(context, startCell);

        playerMovement = movement;

        followCamera.Follow = player.transform;
        playerTransform = player.transform;
    }

    void OnDestroy()
    {
        if (context != null)
            context.State.OnPlayerDied -= HandlePlayerDied;

        treasureManager.OnTreasureCollected -= HandleTreasureCollected;
    }

    private void HandlePlayerDied()
    {
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        // Freeze everything while the death beat plays
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(deathPauseDuration);

        Time.timeScale = 1f;

        cryptManager.ResetForRespawn();
        playerMovement.ResetToStart(level.PlayerStart);

        context.State.FinishReset();
    }

    private void HandleTreasureCollected()
    {
        context.State.AddScore(pointsPerTreasure);
    }
}