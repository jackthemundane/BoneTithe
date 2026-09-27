using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private GameObject firstSelected;
    [SerializeField] private GameObject quitButton;
    [SerializeField] private string battleSceneName = "Battle";

    void Start()
    {
        EventSystem.current.SetSelectedGameObject(firstSelected);

        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            quitButton.SetActive(false);
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void StartBattle()
    {
        SceneManager.LoadScene(battleSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quit requested.");
        Application.Quit();
    }
}