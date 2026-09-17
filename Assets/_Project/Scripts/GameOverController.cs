using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject firstSelected;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public void Show()
    {
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.PlayGameOver();

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;

        EventSystem.current.SetSelectedGameObject(firstSelected);
    }

    public void Restart()
    {
        GameManager.SkipIntros = true;
        Debug.Log("Restart: SkipIntros = true");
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