using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject firstSelected;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private GameContext context;

    public void Initialize(GameContext gameContext)
    {
        context = gameContext;
        context.State.OnGameOver += Show;
    }

    void OnDestroy()
    {
        if (context != null)
            context.State.OnGameOver -= Show;
    }

    private void Show()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;

        EventSystem.current.SetSelectedGameObject(firstSelected);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}