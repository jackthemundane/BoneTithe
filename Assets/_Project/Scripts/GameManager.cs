using UnityEngine;
using Unity.Cinemachine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextAsset levelFile;
    [SerializeField] private MazeBuilder builder;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Vector2Int playerStartCell = new Vector2Int(1, 1);
    [SerializeField] private CinemachineCamera followCamera;

    private MazeGrid maze;

    void Start()
    {
        maze = MazeLoader.Load(levelFile);
        builder.Build(maze);

        SpawnPlayer();
    }

    private void SpawnPlayer()
    {
        Vector3 startPosition = maze.GridToWorld(playerStartCell);
        GameObject player = Instantiate(playerPrefab, startPosition, Quaternion.identity);

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        movement.Initialize(maze, playerStartCell);
        followCamera.Follow = player.transform;
    }
}