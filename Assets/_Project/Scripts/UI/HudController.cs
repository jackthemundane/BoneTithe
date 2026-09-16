using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class HudController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI treasureText;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject kegIndicator;
    [SerializeField] private Image[] lifeIcons;
    [SerializeField] private Sprite lifeLitSprite;
    [SerializeField] private Sprite lifeUnlitSprite;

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
        scoreText.text = $"Score: {context.State.Score}";

        for (int i = 0; i < lifeIcons.Length; i++)
            lifeIcons[i].sprite = i < context.State.Lives ? lifeLitSprite : lifeUnlitSprite;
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