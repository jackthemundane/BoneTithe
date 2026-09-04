using System;

public class GameState
{
    public event Action OnLivesChanged;
    public event Action OnPlayerDied;
    public event Action OnGameOver;

    public int Lives { get; private set; }
    public bool IsDying { get; private set; }

    public GameState(int startingLives)
    {
        Lives = startingLives;
    }

    public void LoseLife()
    {
        // Already dying — ignore further hits until the reset completes
        if (IsDying || Lives <= 0)
            return;

        IsDying = true;

        Lives--;
        OnLivesChanged?.Invoke();

        if (Lives <= 0)
            OnGameOver?.Invoke();
        else
            OnPlayerDied?.Invoke();
    }

    public void FinishReset()
    {
        IsDying = false;
    }
}