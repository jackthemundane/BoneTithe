using TMPro;
using UnityEngine;

public class HudController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI treasureText;
    [SerializeField] private TextMeshProUGUI livesText;

    private GameContext context;

    public void Initialize(GameContext gameContext)
    {
        context = gameContext;
        context.Treasure.OnTreasureCollected += Refresh;
        Refresh();
    }

    public void Refresh()
    {
        if (context == null)
            return;

        treasureText.text = $"Treasure: {context.Treasure.CollectedCount} / {context.Treasure.TotalCount}";
    }

    void OnDestroy()
    {
        if (context != null)
            context.Treasure.OnTreasureCollected -= Refresh;
    }
}