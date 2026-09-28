using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class BattleResultController : MonoBehaviour
{
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text headingText;
    [SerializeField] private TMP_Text[] scoreTexts;
    [SerializeField] private GameObject firstSelected;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    void Awake()
    {
        resultPanel.SetActive(false);
    }

    public void Show(int winnerIndex, PlayerState[] players)
    {
        headingText.text = winnerIndex < 0 ? "Draw!" : $"Player {winnerIndex + 1} Wins!";

        for (int i = 0; i < players.Length; i++)
        {
            scoreTexts[i].text = $"P{i + 1}: {players[i].Score}";
        }

        resultPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(firstSelected);
    }

    public void PlayAgain()
    {
        GameManager.SkipIntros = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        GameManager.SkipIntros = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}