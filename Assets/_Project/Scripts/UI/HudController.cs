using TMPro;
using UnityEngine;

public class HudController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI treasureText;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI scoreText;

    private GameContext context;

    public void Initialize(GameContext gameContext)
    {
        context = gameContext;
        context.Treasure.OnTreasureCollected += Refresh;
        context.State.OnLivesChanged += Refresh;
        context.State.OnScoreChanged += Refresh;

        Refresh();
    }

    public void Refresh()
    {
        if (context == null)
            return;

        treasureText.text = $"Treasure: {context.Treasure.CollectedCount} / {context.Treasure.TotalCount}";
        livesText.text = $"Lives: {context.State.Lives}";
        scoreText.text = $"Score: {context.State.Score}";
    }

    public void Unsubscribe()
    {
        if (context == null)
            return;

        context.Treasure.OnTreasureCollected -= Refresh;
        context.State.OnLivesChanged -= Refresh;
        context.State.OnScoreChanged -= Refresh;
    }

    void OnDestroy()
    {
        Unsubscribe();
    }
}