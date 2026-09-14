using TMPro;
using UnityEngine;

public class HudController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI treasureText;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject kegIndicator;

    private GameContext context;

    public void Initialize(GameContext gameContext)
    {
        context = gameContext;
        context.Treasure.OnTreasureCollected += Refresh;
        context.State.OnLivesChanged += Refresh;
        context.State.OnScoreChanged += Refresh;
        context.State.OnKegChanged += HandleKegChanged;
        kegIndicator.SetActive(context.State.HasKeg);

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
        context.State.OnKegChanged -= HandleKegChanged;
    }

    private void HandleKegChanged()
    {
        kegIndicator.SetActive(context.State.HasKeg);
    }

    void OnDestroy()
    {
        Unsubscribe();
    }
}