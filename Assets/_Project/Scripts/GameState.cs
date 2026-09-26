using System;

public class GameState
{
    public event Action OnLivesChanged;
    public event Action OnPlayerDied;
    public event Action OnGameOver;
    public event Action OnScoreChanged;
    public event Action OnLevelComplete;
    public event Action OnReadyChanged;
    public event Action OnAuraChanged;
    public event Action OnKegChanged;
    public event Action OnGateUnlocked;

    public int Lives { get; private set; }
    public bool IsDying { get; private set; }
    public bool IsReady { get; private set; } = true;
    public bool AuraActive { get; private set; }
    public bool HasKeg { get; private set; }
    public int LastLevelScore { get; private set; }
    public bool IsPaused { get; private set; }

    private int bankedScore;
    private int levelScore;
    public int Score => bankedScore + levelScore;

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
        ForfeitLevelScore();
        OnLivesChanged?.Invoke();

        if (Lives <= 0)
            OnGameOver?.Invoke();
        else
            OnPlayerDied?.Invoke();
    }

    public void AddScore(int amount)
    {
        levelScore += amount;
        OnScoreChanged?.Invoke();
    }

    public void ForfeitLevelScore()
    {
        levelScore = 0;
        OnScoreChanged?.Invoke();
    }

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
    }

    public void BankLevelScore()
    {
        LastLevelScore = levelScore;
        bankedScore += levelScore;
        levelScore = 0;
        OnScoreChanged?.Invoke();
    }

    public void CompleteLevel()
    {
        BankLevelScore();
        OnLevelComplete?.Invoke();
    }

    public void UnlockGate()
    {
        OnGateUnlocked?.Invoke();
    }

    public void FinishReset()
    {
        IsDying = false;
    }

    public void ActivateAura()
    {
        AuraActive = true;
        OnAuraChanged?.Invoke();
    }

    public void EndAura()
    {
        if (!AuraActive)
            return;

        AuraActive = false;
        OnAuraChanged?.Invoke();
    }

    public void TakeKeg()
    {
        if (HasKeg)
            return;

        HasKeg = true;
        OnKegChanged?.Invoke();
    }

    public void SpendKeg()
    {
        if (!HasKeg)
            return;

        HasKeg = false;
        OnKegChanged?.Invoke();
    }

    public void BeginCountdown()
    {
        IsReady = false;
        OnReadyChanged?.Invoke();
    }

    public void FinishCountdown()
    {
        IsReady = true;
        OnReadyChanged?.Invoke();
    }
}