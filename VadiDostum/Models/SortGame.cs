using VadiDostum.Services;

namespace VadiDostum.Models;

/// <summary>Send each piece of waste to the right bin before the time runs out.</summary>
public class SortGame : MiniGame
{
    private const int StartLives = 3;

    private static readonly int[] ItemCounts = [8, 12, 16];
    private static readonly int[] TimeLimits = [60, 42, 28];

    private readonly List<TrashType> _items;
    private int _index;
    private int _ticksLeft;

    public SortGame(int level, Random? random = null) : base(level, random)
    {
        _items = Catalog.Trash.Concat(Catalog.Trash)
            .OrderBy(_ => Random.Next())
            .Take(ItemCounts[Level - 1])
            .ToList();
        _ticksLeft = TimeLimits[Level - 1];
        Message = "Doğru kutuyu seç!";
    }

    public TrashType CurrentItem => _items[_index];
    public int Lives { get; private set; } = StartLives;

    public override GameKind Kind => GameKind.Sort;
    public override string Title => "Atık bandı";
    public override string ProgressText => $"Atık: {_index + 1} / {_items.Count}";
    public override string LimitText => $"Hak: {Lives}";
    public override double LimitLeft => (double)_ticksLeft / TimeLimits[Level - 1];

    public override void Tick()
    {
        if (IsOver) return;
        _ticksLeft--;
        if (_ticksLeft <= 0) NextItem(false, "Süre doldu.");
    }

    public void Sort(string bin)
    {
        if (IsOver) return;
        bool isCorrect = bin == CurrentItem.Bin;
        NextItem(isCorrect, isCorrect ? "Doğru!" : "Olmadı.");
    }

    private void NextItem(bool isCorrect, string message)
    {
        Message = $"{message} {CurrentItem.Name}: {CurrentItem.Bin} kutusu.";
        if (!isCorrect) Lives--;

        if (Lives == 0) Finish(false);
        else if (_index == _items.Count - 1) Finish(true);
        else
        {
            _index++;
            _ticksLeft = TimeLimits[Level - 1];
        }
    }
}
