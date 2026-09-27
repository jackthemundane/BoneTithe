using TMPro;
using UnityEngine;

public class BattleHudController : MonoBehaviour
{
    [SerializeField] private TMP_Text[] scoreTexts;

    private PlayerState[] players;

    public void Initialize(PlayerState[] playerStates)
    {
        players = playerStates;

        foreach (PlayerState player in players)
        {
            player.OnScoreChanged += Refresh;
        }

        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < players.Length; i++)
        {
            scoreTexts[i].text = $"P{i + 1}: {players[i].Score}";
        }
    }

    void OnDestroy()
    {
        if (players == null)
        {
            return;
        }

        foreach (PlayerState player in players)
        {
            player.OnScoreChanged -= Refresh;
        }
    }
}