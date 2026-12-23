using VadiDostum.Services;

namespace VadiDostum.Models;

/// <summary>Find the matching pairs before the moves run out.</summary>
public class MemoryGame : MiniGame
{
    private const int LookTicks = TicksPerSecond * 6 / 5;

    private static readonly int[] PairCounts = [4, 6, 8];
    private static readonly int[] MoveLimits = [10, 15, 20];

    private readonly List<MemoryCard> _open = [];
    private int _ticksUntilClose;

    public MemoryGame(int level, Random? random = null) : base(level, random)
    {
        var images = Catalog.Animals.Select(a => a.Image)
            .Concat(Catalog.Plants.Select(p => p.Image))
            .OrderBy(_ => Random.Next())
            .Take(PairCounts[Level - 1])
            .ToList();

        // Every picture is used twice, then the cards are shuffled.
        Cards = images.Concat(images)
            .OrderBy(_ => Random.Next())
            .Select(image => new MemoryCard { Image = image })
            .ToList();

        MovesLeft = MoveLimits[Level - 1];
        Message = "İki kart çevir.";
    }

    public List<MemoryCard> Cards { get; }
    public int MovesLeft { get; private set; }
    public int PairsFound => Cards.Count(c => c.IsMatched) / 2;

    public override GameKind Kind => GameKind.Memory;
    public override string Title => "Doğa hafızası";
    public override string ProgressText => $"Çift: {PairsFound} / {Cards.Count / 2}";
    public override string LimitText => $"Hamle: {MovesLeft}";
    public override double LimitLeft => (double)MovesLeft / MoveLimits[Level - 1];

    public void Flip(int index)
    {
        var card = Cards[index];
        if (IsOver || _ticksUntilClose > 0 || card.IsOpen || card.IsMatched) return;

        card.IsOpen = true;
        _open.Add(card);
        if (_open.Count < 2) return;

        MovesLeft--;
        if (_open[0].Image == _open[1].Image)
        {
            foreach (var match in _open) match.IsMatched = true;
            _open.Clear();
            Message = $"Eşleşti! {PairsFound} çift buldun.";
        }
        else
        {
            _ticksUntilClose = LookTicks;
            Message = "Aynı değil. Yerlerini aklında tut.";
        }

        if (Cards.All(c => c.IsMatched)) Finish(true);
        else if (MovesLeft == 0) Finish(false);
    }

    /// <summary>Two different cards stay open for a short time, then they close.</summary>
    public override void Tick()
    {
        if (IsOver || _ticksUntilClose == 0) return;

        _ticksUntilClose--;
        if (_ticksUntilClose > 0) return;

        foreach (var card in _open) card.IsOpen = false;
        _open.Clear();
    }
}

public class MemoryCard
{
    public string Image { get; init; } = "";
    public bool IsOpen { get; set; }
    public bool IsMatched { get; set; }
}
