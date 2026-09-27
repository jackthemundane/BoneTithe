using Unity.Cinemachine;
using UnityEngine.InputSystem;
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

    private LevelData level;
    private GameContext context;
    private readonly PlayerState[] players = { new PlayerState(), new PlayerState() };

    void Start()
    {
        level = MazeLoader.Load(mapFile);

        builder.Build(level.Grid);
        boneManager.Spawn(level);

        OccupantGrid occupants = new OccupantGrid(level.Grid.Width, level.Grid.Height);
        GameState state = new GameState(1);

        context = new GameContext(level.Grid, builder, boneManager, auraPickupManager, level.ExitCell, occupants, cryptManager, state);

        SpawnPlayer(0);
        SpawnPlayer(1);
        hud.Initialize(players);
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
        string ownerName = owner != null ? owner.name : "nobody";
        Debug.Log($"P{victimIndex + 1} was blasted by {ownerName}");
    }
}