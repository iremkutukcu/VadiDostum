namespace VadiDostum.Models;

public enum GameKind { River, Memory, Sort }

/// <summary>What the three mini games have in common.</summary>
public abstract class MiniGame
{
    public const int MaxLevel = 3;
    public const int TicksPerSecond = 25;

    /// <summary>From the third right move in a row, every right move counts double.</summary>
    private const int MovesForCombo = 3;

    protected MiniGame(int level, Random? random)
    {
        Level = Math.Clamp(level, 1, MaxLevel);
        Random = random ?? new Random();
    }

    protected Random Random { get; }

    public int Level { get; }
    public string Message { get; protected set; } = "";
    public int Score { get; private set; }

    /// <summary>How many right moves were made in a row.</summary>
    public int Combo { get; private set; }
    public bool IsComboOn => Combo >= MovesForCombo;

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

    /// <summary>The page calls this 25 times a second.</summary>
    public abstract void Tick();

    /// <summary>Adds the points of a right move and returns how many they were.</summary>
    protected int AddPoints()
    {
        Combo++;
        int points = IsComboOn ? 2 : 1;
        Score += points;
        return points;
    }

    protected void EndCombo() => Combo = 0;

    protected void LosePoints(int points) => Score = Math.Max(0, Score - points);

    public void GiveUp() => Finish(false);

    protected void Finish(bool won)
    {
        if (IsOver) return;
        IsOver = true;
        IsWon = won;
    }
}
