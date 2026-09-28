using TMPro;
using UnityEngine;

public class BattleHudController : MonoBehaviour
{
    [SerializeField] private TMP_Text[] scoreTexts;
    [SerializeField] private TMP_Text timerText;

    private PlayerState[] players;

    void Awake()
    {
        timerText.gameObject.SetActive(false);
    }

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

    public void SetTimer(float secondsLeft)
    {
        timerText.gameObject.SetActive(true);
        timerText.text = Mathf.CeilToInt(Mathf.Max(secondsLeft, 0f)).ToString();
    }
}