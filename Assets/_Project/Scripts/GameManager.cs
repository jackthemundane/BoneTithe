using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextAsset[] levelFiles;
    [SerializeField] private MazeBuilder builder;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Vector2Int playerStartCell = new Vector2Int(1, 1);
    [SerializeField] private CinemachineCamera followCamera;
    [SerializeField] private BoneManager boneManager;
    [SerializeField] private CryptManager cryptManager;
    [SerializeField] private HudController hud;
    [SerializeField] private GameOverController gameOverController;
    [SerializeField] private ToastController toastController;
    [SerializeField] private LevelIntro[] levelIntros;
    [SerializeField] private LevelIntroController levelIntroController;
    [SerializeField] private PauseController pauseController;
    [SerializeField] private GameCompleteController gameCompleteController;
    [SerializeField] private int startingLives = 3;
    [SerializeField] private float deathPauseDuration = 1.5f;
    [SerializeField] private int pointsPerBone = 100;
    [SerializeField] private GameObject startingEnemyPrefab;
    [SerializeField] private Transform enemyParent;
    [SerializeField] private float auraDuration = 8f;
    [SerializeField] private AuraPickupManager auraPickupManager;
    [SerializeField] private float readyDuration = 2f;
    [SerializeField] private ReadyPanelController readyPanelController;
    [SerializeField] private float auraWarningTime = 3f;
    [SerializeField] private Transform placedKegParent;
    [SerializeField] private LevelCompleteController levelCompleteController;
    [SerializeField] private float levelCompleteDuration = 2f;
    [SerializeField] private DebugControls debugControls;
    [SerializeField] private CinemachineCamera exitCamera;
    [SerializeField] private Transform exitFocus;
    [SerializeField] private float exitBlendTime = 1f;
    [SerializeField] private float exitHoldTime = 1.5f;

    private LevelData level;
    private GameContext context;
    private Transform playerTransform;
    private PlayerMovement playerMovement;
    private int currentLevelIndex;
    private GameState gameState;
    private readonly List<GameObject> startingEnemies = new List<GameObject>();
    private float auraTimer;
    private bool warningPlayed;
    public static bool SkipIntros;

    void Start()
    {
        gameState = new GameState(startingLives);
        gameState.OnPlayerDied += HandlePlayerDied;
        gameState.OnGameOver += HandleGameOver;
        gameState.OnLevelComplete += HandleLevelComplete;
        gameState.OnAuraChanged += HandleAuraChanged;

        LoadLevel(0);
    }

    void Update()
    {
        if (!gameState.AuraActive)
            return;

        auraTimer -= Time.deltaTime;

        if (!warningPlayed && auraTimer <= auraWarningTime)
        {
            warningPlayed = true;
            AudioManager.Instance.PlayAuraWarning();
        }

        if (auraTimer <= 0f)
            gameState.EndAura();
    }

    private void UnsubscribeFromLevel()
    {
        if (context == null)
            return;

        boneManager.OnBoneCollected -= HandleBonesCollected;

        hud.Unsubscribe();
        readyPanelController.Unsubscribe();
        toastController.Unsubscribe();
    }

    private void LoadLevel(int index)
    {
        UnsubscribeFromLevel();
        AudioManager.Instance.StopSfx();

        currentLevelIndex = index;

        builder.Clear();
        boneManager.Clear();
        cryptManager.Clear();
        auraPickupManager.Clear();

        ClearPlacedKegs();
        ClearStartingEnemies();
        gameState.EndAura();

        level = MazeLoader.Load(levelFiles[index]);

        builder.Build(level.Grid);
        boneManager.Spawn(level);
        auraPickupManager.Spawn(level);

        OccupantGrid occupants = new OccupantGrid(level.Grid.Width, level.Grid.Height);

        context = new GameContext(level.Grid, builder, boneManager, auraPickupManager, level.ExitCell, occupants, cryptManager, gameState);

        hud.Initialize(context);
        pauseController.Initialize(context);
        readyPanelController.Initialize(context);
        toastController.Initialize(context);
        debugControls.Initialize(context);

        SpawnPlayer();
        PlaceStartingEnemies();

        cryptManager.Initialize(context, level, playerTransform);

        boneManager.OnBoneCollected += HandleBonesCollected;

        StartCoroutine(StartLevelSequence());
    }

    private IEnumerator StartLevelSequence()
    {
        if (!SkipIntros && currentLevelIndex < levelIntros.Length && !string.IsNullOrWhiteSpace(levelIntros[currentLevelIndex].title))
        {
            yield return levelIntroController.Show(levelIntros[currentLevelIndex]);
        }

        yield return ReadySequence(true);
    }

    private void HandleLevelComplete()
    {
        StartCoroutine(LevelCompleteSequence());
    }

    private IEnumerator LevelCompleteSequence()
    {
        int next = currentLevelIndex + 1;

        if (next >= levelFiles.Length)
        {
            gameCompleteController.Show(gameState.Score);
            yield break;
        }

        AudioManager.Instance.PlayLevelComplete();

        Time.timeScale = 0f;

        levelCompleteController.Show(
            currentLevelIndex + 1,
            levelFiles.Length,
            gameState.LastLevelScore,
            gameState.Score);

        yield return new WaitForSecondsRealtime(levelCompleteDuration);

        levelCompleteController.Hide();

        Time.timeScale = 1f;

        LoadLevel(next);
    }

    private void SpawnPlayer()
    {
        if (playerTransform != null)
        {
            Destroy(playerTransform.gameObject);
        }

        Vector2Int startCell = level.PlayerStart;
        Vector3 startPosition = level.Grid.GridToWorld(startCell);

        GameObject player = Instantiate(playerPrefab, startPosition, Quaternion.identity);

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        movement.Initialize(context, startCell);
        movement.OnBlasted += _ => gameState.LoseLife();

        PlayerAuraVisual auraVisual = player.GetComponent<PlayerAuraVisual>();
        auraVisual.Initialize(context);

        movement.SetKegParent(placedKegParent);

        playerMovement = movement;

        followCamera.Follow = player.transform;
        playerTransform = player.transform;
        cryptManager.SetPlayer(playerTransform);
    }

    private void PlaceStartingEnemies()
    {
        foreach (Vector2Int cell in level.ZombiePositions)
        {
            GameObject enemy = Instantiate(startingEnemyPrefab, context.Grid.GridToWorld(cell), Quaternion.identity, enemyParent);

            EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
            movement.Initialize(context, cell, playerTransform);

            movement.OnDeath = () => startingEnemies.Remove(enemy);

            startingEnemies.Add(enemy);
        }
    }

    private void ClearStartingEnemies()
    {
        foreach (GameObject enemy in startingEnemies)
            if (enemy != null)
                Destroy(enemy);

        startingEnemies.Clear();
    }

    private void ClearPlacedKegs()
    {
        for (int i = placedKegParent.childCount - 1; i >= 0; i--)
            Destroy(placedKegParent.GetChild(i).gameObject);
    }

    void OnDestroy()
    {
        if (gameState != null)
        {
            gameState.OnPlayerDied -= HandlePlayerDied;
            gameState.OnLevelComplete -= HandleLevelComplete;
            gameState.OnAuraChanged -= HandleAuraChanged;
        }

        boneManager.OnBoneCollected -= HandleBonesCollected;
    }

    private void HandlePlayerDied()
    {
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        float deathLength = playerMovement.PlayDeath();

        AudioManager.Instance.PlayPlayerDeath();

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(deathPauseDuration);

        Time.timeScale = 1f;

        cryptManager.ResetForRespawn();
        SpawnPlayer();
        ClearStartingEnemies();
        ClearPlacedKegs();
        PlaceStartingEnemies();
        gameState.EndAura();
        gameState.SpendKeg();

        context.State.FinishReset();

        yield return ReadySequence();
    }

    private void HandleGameOver()
    {
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        float deathLength = playerMovement.PlayDeath();

        AudioManager.Instance.PlayPlayerDeath();

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(deathLength + deathPauseDuration);

        gameOverController.Show();
    }

    private IEnumerator ReadySequence(bool showExit = false)
    {
        gameState.BeginCountdown();

        if (showExit)
        {
            yield return ShowExit();
        }

        yield return new WaitForSeconds(readyDuration);

        gameState.FinishCountdown();
    }

    private IEnumerator ShowExit()
    {
        exitFocus.position = level.Grid.GridToWorld(level.ExitCell);
        exitCamera.gameObject.SetActive(true);

        yield return new WaitForSeconds(exitBlendTime + exitHoldTime);

        exitCamera.gameObject.SetActive(false);
    }

    private void HandleBonesCollected()
    {
        context.State.AddScore(pointsPerBone);
    }

    private void HandleAuraChanged()
    {
        if (gameState.AuraActive)
        {
            auraTimer = auraDuration;
            warningPlayed = false;
        }
    }
}