using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private GameObject firstSelectedOnPause;

    private bool isPaused;
    private GameContext context;

    void Update()
    {
        bool pausePressed = false;

        if (Keyboard.current != null && (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame))
        {
            pausePressed = true;
        }

        if (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame)
        {
            pausePressed = true;
        }

        if (pausePressed)
        {
            TogglePause();
        }
    }

    public void Initialize(GameContext gameContext)
    {
        context = gameContext;
    }

    public void TogglePause()
    {
        if (context != null && (context.State.Lives <= 0 || context.State.IsDying))
        {
            return;
        }

        // TEMP until GamePhase: don't open pause over another frozen screen
        if (!isPaused && Time.timeScale == 0f)
        {
            return;
        }

        isPaused = !isPaused;

        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
        AudioListener.pause = isPaused;

        if (context != null)
        {
            context.State.SetPaused(isPaused);
        }

        if (isPaused)
        {
            EventSystem.current.SetSelectedGameObject(firstSelectedOnPause);
        }
    }

    public void Resume()
    {
        if (isPaused)
            TogglePause();
    }

    public void RestartLevel()
    {
        GameManager.SkipIntros = true;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        GameManager.SkipIntros = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}