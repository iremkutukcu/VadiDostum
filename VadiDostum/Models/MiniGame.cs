namespace VadiDostum.Models;

public enum GameKind { River, Memory, Sort }

/// <summary>What the three mini games have in common.</summary>
public abstract class MiniGame
{
    public const int MaxLevel = 3;
    public const int TicksPerSecond = 10;

    protected MiniGame(int level, Random? random)
    {
        Level = Math.Clamp(level, 1, MaxLevel);
        Random = random ?? new Random();
    }

    protected Random Random { get; }

    public int Level { get; }
    public string Message { get; protected set; } = "";
    public bool IsOver { get; private set; }
    public bool IsWon { get; private set; }

    public abstract GameKind Kind { get; }
    public abstract string Title { get; }

    /// <summary>For example "Puan: 3 / 8".</summary>
    public abstract string ProgressText { get; }

    /// <summary>For example "Süre: 24".</summary>
    public abstract string LimitText { get; }

    /// <summary>How much time or how many moves are left, from 1 down to 0.</summary>
    public abstract double LimitLeft { get; }

    /// <summary>The page calls this ten times a second.</summary>
    public abstract void Tick();

    public void GiveUp() => Finish(false);

    protected void Finish(bool won)
    {
        if (IsOver) return;
        IsOver = true;
        IsWon = won;
    }
}
