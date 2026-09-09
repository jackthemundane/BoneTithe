using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

public class GameCompleteController : MonoBehaviour
{
    [SerializeField] private GameObject completePanel;
    [SerializeField] private GameObject firstSelected;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public void Show(int finalScore)
    {
        completePanel.SetActive(true);
        Time.timeScale = 0f;

        finalScoreText.text = $"Final Score: {finalScore}";

        EventSystem.current.SetSelectedGameObject(firstSelected);
    }

    public void PlayAgain()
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