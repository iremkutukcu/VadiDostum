using VadiDostum.Services;

namespace VadiDostum.Models;

/// <summary>Tap the trash before it floats away. Do not tap the animals.</summary>
public class RiverGame : MiniGame
{
    public const int Rows = 5;
    public const int Columns = 3;
    private const int TotalTicks = 30 * TicksPerSecond;
    private const int AnimalChancePercent = 30;

    private static readonly int[] Targets = [8, 13, 18];
    private static readonly int[] LifeTicks = [17, 13, 10];
    private static readonly int[] SpawnTicks = [7, 5, 4];
    private static readonly string[] RiverAnimals = ["balik", "kurbaga"];

    private int _ticksLeft = TotalTicks;

    public RiverGame(int level, Random? random = null) : base(level, random)
    {
        Message = "Yalnızca çöplere dokun!";
    }

    /// <summary>One entry for each cell. Null means empty water.</summary>
    public Floater?[] Cells { get; } = new Floater?[Rows * Columns];

    public int Score { get; private set; }
    public int Target => Targets[Level - 1];

    public override GameKind Kind => GameKind.River;
    public override string Title => "Nehir temizliği";
    public override string ProgressText => $"Puan: {Score} / {Target}";
    public override string LimitText => $"Süre: {(_ticksLeft + TicksPerSecond - 1) / TicksPerSecond}";
    public override double LimitLeft => (double)_ticksLeft / TotalTicks;

    public override void Tick()
    {
        if (IsOver) return;
        _ticksLeft--;

        for (int i = 0; i < Cells.Length; i++)
        {
            var floater = Cells[i];
            if (floater is null) continue;
            floater.TicksLeft--;
            if (floater.TicksLeft <= 0) Cells[i] = null;
        }

        if (_ticksLeft % SpawnTicks[Level - 1] == 0) AddFloater();
        if (_ticksLeft <= 0) Finish(false);
    }

    public void Tap(int cell)
    {
        if (IsOver || Cells[cell] is not { } floater) return;

        Cells[cell] = null;
        Score = Math.Max(0, Score + (floater.IsAnimal ? -2 : 1));
        Message = floater.IsAnimal ? "Dikkat, o bir canlıydı! -2" : "Topladın! +1";
        if (Score >= Target) Finish(true);
    }

    private void AddFloater()
    {
        var empty = Enumerable.Range(0, Cells.Length).Where(i => Cells[i] is null).ToList();
        if (empty.Count == 0) return;

        bool isAnimal = Random.Next(100) < AnimalChancePercent;
        string image = isAnimal
            ? $"animal_{RiverAnimals[Random.Next(RiverAnimals.Length)]}.png"
            : Catalog.Trash[Random.Next(Catalog.Trash.Count)].Image;

        int cell = empty[Random.Next(empty.Count)];
        Cells[cell] = new Floater { Image = image, IsAnimal = isAnimal, TicksLeft = LifeTicks[Level - 1] };
    }
}

/// <summary>Something floating in the river.</summary>
public class Floater
{
    public string Image { get; init; } = "";
    public bool IsAnimal { get; init; }
    public int TicksLeft { get; set; }
}
