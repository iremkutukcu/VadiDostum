using VadiDostum.Services;

namespace VadiDostum.Models;

/// <summary>Waste slides on a belt. Send the first piece to the right bin before it falls off the end.</summary>
public class SortGame : MiniGame
{
    private const int StartLives = 3;
    private const double Gap = 0.26;

    // One number for each level.
    private static readonly int[] Targets = [12, 18, 26];
    private static readonly double[] SecondsToCross = [7, 5.5, 4.2];

    public SortGame(int level, Random? random = null) : base(level, random)
    {
        Message = "En öndeki atığın kutusunu seç!";
        AddItem(Gap);
        AddItem();
    }

    /// <summary>The first item is the one closest to the end. The belt is never empty.</summary>
    public List<MovingItem> Items { get; } = [];
    public TrashType CurrentTrash => Items[0].Trash!;
    public int Lives { get; private set; } = StartLives;
    public int Target => Targets[Level - 1];

    public override GameKind Kind => GameKind.Sort;
    public override string Title => "Atık bandı";
    public override string ProgressText => $"Puan: {Score} / {Target}";
    public override string LimitText => $"Hak: {Lives}";
    public override double LimitLeft => (double)Lives / StartLives;

    public override void Tick()
    {
        if (IsOver) return;

        foreach (var item in Items) item.Position += 1 / (SecondsToCross[Level - 1] * TicksPerSecond);

        if (Items[^1].Position >= Gap) AddItem();
        if (Items[0].Position >= 1) MakeMistake("Bandın sonuna geldi.");
    }

    public void Sort(string bin)
    {
        if (IsOver) return;
        if (bin != CurrentTrash.Bin)
        {
            MakeMistake("Olmadı.");
            return;
        }

        Message = $"Doğru! +{AddPoints()}";
        RemoveFirst();
        if (Score >= Target) Finish(true);
    }

    private void MakeMistake(string reason)
    {
        Message = $"{reason} {CurrentTrash.Name}: {CurrentTrash.Bin} kutusu.";
        EndCombo();
        Lives--;
        RemoveFirst();
        if (Lives == 0) Finish(false);
    }

    private void RemoveFirst()
    {
        Items.RemoveAt(0);
        if (Items.Count == 0) AddItem();
    }

    private void AddItem(double position = 0)
    {
        var trash = Catalog.Trash[Random.Next(Catalog.Trash.Count)];
        Items.Add(new MovingItem { Image = trash.Image, Trash = trash, Position = position });
    }
}
