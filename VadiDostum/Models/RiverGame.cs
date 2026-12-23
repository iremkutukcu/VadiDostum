using VadiDostum.Services;

namespace VadiDostum.Models;

/// <summary>Tap the trash before the river carries it away. Do not tap the animals.</summary>
public class RiverGame : MiniGame
{
    public const int Lanes = 4;
    private const int TotalTicks = 30 * TicksPerSecond;
    private const int AnimalChancePercent = 30;
    private const int AnimalPenalty = 2;

    // One number for each level.
    private static readonly int[] Targets = [12, 20, 28];
    private static readonly double[] SecondsToCross = [4.5, 3.6, 2.8];
    private static readonly double[] SecondsBetween = [0.7, 0.55, 0.42];
    private static readonly string[] RiverAnimals = ["balik", "kurbaga"];

    private int _ticksLeft = TotalTicks;
    private int _ticksToNext = 1;
    private int _lastLane;

    public RiverGame(int level, Random? random = null) : base(level, random)
    {
        Message = "Yalnızca çöplere dokun!";
    }

    public List<MovingItem> Items { get; } = [];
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

        foreach (var item in Items) item.Position += 1 / (SecondsToCross[Level - 1] * TicksPerSecond);

        if (Items.Any(i => i.Position >= 1 && !i.IsAnimal))
        {
            EndCombo();
            Message = "Bir çöp kaçtı!";
        }
        Items.RemoveAll(i => i.Position >= 1);

        _ticksToNext--;
        if (_ticksToNext == 0) AddItem();
        if (_ticksLeft == 0) Finish(false);
    }

    public void Tap(MovingItem item)
    {
        if (IsOver || !Items.Remove(item)) return;

        if (item.IsAnimal)
        {
            EndCombo();
            LosePoints(AnimalPenalty);
            Message = $"Dikkat, o bir canlıydı! -{AnimalPenalty}";
        }
        else
        {
            Message = $"Topladın! +{AddPoints()}";
        }
        if (Score >= Target) Finish(true);
    }

    private void AddItem()
    {
        _ticksToNext = (int)(SecondsBetween[Level - 1] * TicksPerSecond);

        // Never the same lane twice in a row, so the pictures do not cover each other.
        _lastLane = (_lastLane + Random.Next(1, Lanes)) % Lanes;
        bool isAnimal = Random.Next(100) < AnimalChancePercent;
        string image = isAnimal
            ? $"animal_{RiverAnimals[Random.Next(RiverAnimals.Length)]}.png"
            : Catalog.Trash[Random.Next(Catalog.Trash.Count)].Image;

        Items.Add(new MovingItem { Image = image, Lane = _lastLane, IsAnimal = isAnimal });
    }
}
