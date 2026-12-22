using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

public partial class RiverViewModel : MiniGameViewModel
{
    public RiverViewModel(GameSession session)
        : base(session, level => new RiverGame(level), GameKind.River)
    {
        Cells = Enumerable.Range(0, River.Cells.Length)
            .Select(i => new RiverCell(i, i / RiverGame.Columns, i % RiverGame.Columns))
            .ToList();
        ShowStatus();
    }

    private RiverGame River => (RiverGame)Game;

    public List<RiverCell> Cells { get; }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task TapAsync(RiverCell cell)
    {
        River.Tap(cell.Index);
        return UpdateAsync();
    }

    protected override void ShowBoard()
    {
        foreach (var cell in Cells)
        {
            var floater = River.Cells[cell.Index];
            if (floater is not null) cell.Image = floater.Image;
            cell.IsFull = floater is not null;
        }
    }
}

public partial class RiverCell : ObservableObject
{
    public RiverCell(int index, int row, int column)
    {
        Index = index;
        Row = row;
        Column = column;
    }

    public int Index { get; }
    public int Row { get; }
    public int Column { get; }

    [ObservableProperty] private string? _image;
    [ObservableProperty] private bool _isFull;
}
