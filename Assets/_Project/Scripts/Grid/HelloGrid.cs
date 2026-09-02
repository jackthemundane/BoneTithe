using UnityEngine;

public class HelloGrid : MonoBehaviour
{
    [SerializeField] private TextAsset levelFile;
    [SerializeField] private MazeBuilder builder;

    void Start()
    {
        if (levelFile == null)
        {
            Debug.LogError("No level file assigned.");
            return;
        }

        if (builder == null)
        {
            Debug.LogError("No maze builder assigned.");
            return;
        }

        MazeGrid maze = MazeLoader.Load(levelFile);
        Debug.Log($"Loaded maze: {maze.Width} x {maze.Height}");

        builder.Build(maze);
    }
}