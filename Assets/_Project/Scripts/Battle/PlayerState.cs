using System;

public class PlayerState
{
    public event Action OnScoreChanged;

    public int Score { get; private set; }

    public void AddScore(int amount)
    {
        Score += amount;
        OnScoreChanged?.Invoke();
    }

    public int TakeAll()
    {
        int taken = Score;
        Score = 0;
        OnScoreChanged?.Invoke();
        return taken;
    }
}