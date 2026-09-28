using Unity.Cinemachine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [SerializeField] private TextAsset mapFile;
    [SerializeField] private MazeBuilder builder;
    [SerializeField] private BoneManager boneManager;
    [SerializeField] private AuraPickupManager auraPickupManager;
    [SerializeField] private CryptManager cryptManager;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform placedKegParent;
    [SerializeField] private CinemachineCamera followCamera;
    [SerializeField] private BattleHudController hud;
    [SerializeField] private int pointsPerBone = 100;
    [SerializeField] private BonePileManager bonePiles;
    [SerializeField] private float respawnDelay = 3f;
    [SerializeField] private float gateCountdown = 60f;
    [SerializeField] private BattleResultController resultController;
    [SerializeField] private CinemachineTargetGroup playerGroup;
    [SerializeField] private float groupMemberRadius = 1.5f;

    private LevelData level;
    private GameContext context;
    private readonly PlayerState[] players = { new PlayerState(), new PlayerState() };
    private readonly PlayerMovement[] movements = new PlayerMovement[2];
    private float matchTimer;
    private bool timerRunning;
    private bool matchOver;

    void Start()
    {
        level = MazeLoader.Load(mapFile);

        builder.Build(level.Grid);
        boneManager.Spawn(level);

        OccupantGrid occupants = new OccupantGrid(level.Grid.Width, level.Grid.Height);
        GameState state = new GameState(1);

        context = new GameContext(level.Grid, builder, boneManager, auraPickupManager, level.ExitCell, occupants, cryptManager, state);

        bonePiles.Initialize(level.Grid);
        SpawnPlayer(0);
        SpawnPlayer(1);
        hud.Initialize(players);
        context.State.OnGateUnlocked += HandleGateUnlocked;
    }

    void Update()
    {
        if (!timerRunning || matchOver)
        {
            return;
        }

        matchTimer -= Time.deltaTime;
        hud.SetTimer(matchTimer);

        if (matchTimer <= 0f)
        {
            EndMatch();
        }
    }

    private void SpawnPlayer(int playerIndex)
    {
        Vector2Int startCell = level.GetBattleStart(playerIndex);
        Vector3 position = level.Grid.GridToWorld(startCell);

        GameObject player = Instantiate(playerPrefab, position, Quaternion.identity);

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        movement.Initialize(context, startCell);
        movement.SetInput(CreateInput(playerIndex));
        movement.SetKegParent(placedKegParent);
        movement.OnCollectedBone += () => players[playerIndex].AddScore(pointsPerBone);
        movement.EnableUnlimitedKegs();
        movements[playerIndex] = movement;
        movement.OnArrived += cell => HandleArrived(playerIndex, cell);

        playerGroup.AddMember(player.transform, 1f, groupMemberRadius);

        player.GetComponent<PlayerAuraVisual>().Initialize(context);

        player.name = $"Player{playerIndex + 1}";
        movement.OnBlasted += owner => HandleBlasted(playerIndex, owner);
    }

    private static IPlayerInput CreateInput(int playerIndex)
    {
        if (playerIndex == 0)
        {
            return new KeyboardSchemeInput(Key.W, Key.S, Key.A, Key.D, Key.Space);
        }

        return new KeyboardSchemeInput(Key.UpArrow, Key.DownArrow, Key.LeftArrow, Key.RightArrow, Key.Enter);
    }

    private void HandleBlasted(int victimIndex, PlayerMovement owner)
    {
        PlayerMovement victim = movements[victimIndex];

        if (victim == null)
        {
            return;
        }

        movements[victimIndex] = null;
        playerGroup.RemoveMember(victim.transform);

        Vector2Int cell = level.Grid.WorldToGrid(victim.transform.position);
        int dropped = players[victimIndex].TakeAll();

        if (dropped > 0)
        {
            bonePiles.Drop(cell, dropped);
        }

        victim.enabled = false;
        float deathLength = victim.PlayDeath();
        Destroy(victim.gameObject, deathLength);

        StartCoroutine(RespawnAfterDelay(victimIndex));
    }

    private void HandleArrived(int playerIndex, Vector2Int cell)
    {
        if (bonePiles.TryCollect(cell, out int value))
        {
            players[playerIndex].AddScore(value);
        }

        if (level.Grid.GetCellType(cell) == CellType.ExitOpen)
        {
            EndMatch();
        }
    }

    private IEnumerator RespawnAfterDelay(int playerIndex)
    {
        yield return new WaitForSeconds(respawnDelay);
        SpawnPlayer(playerIndex);
    }

    private void HandleGateUnlocked()
    {
        matchTimer = gateCountdown;
        timerRunning = true;
    }

    private void EndMatch()
    {
        if (matchOver)
        {
            return;
        }

        matchOver = true;
        timerRunning = false;

        Time.timeScale = 0f;
        AudioManager.Instance.PlayLevelComplete();

        resultController.Show(GetWinner(), players);
    }

    private int GetWinner()
    {
        if (players[0].Score > players[1].Score)
        {
            return 0;
        }

        if (players[1].Score > players[0].Score)
        {
            return 1;
        }

        return -1;
    }
}