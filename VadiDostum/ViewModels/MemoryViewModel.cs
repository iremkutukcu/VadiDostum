using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

public partial class MemoryViewModel : MiniGameViewModel
{
    private const int Columns = 4;

    public MemoryViewModel(GameSession session)
        : base(session, level => new MemoryGame(level), GameKind.Memory)
    {
        Cards = Memory.Cards
            .Select((card, i) => new CardView(i, i / Columns, i % Columns, card.Image))
            .ToList();
        ShowStatus();
    }

    private MemoryGame Memory => (MemoryGame)Game;

    public List<CardView> Cards { get; }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task FlipAsync(CardView card)
    {
        Memory.Flip(card.Index);
        return UpdateAsync();
    }

    protected override void ShowBoard()
    {
        foreach (var card in Cards)
        {
            var state = Memory.Cards[card.Index];
            card.IsMatched = state.IsMatched;
            card.IsFaceUp = state.IsOpen || state.IsMatched;
        }
    }
}

public partial class CardView : ObservableObject
{
    public CardView(int index, int row, int column, string image)
    {
        Index = index;
        Row = row;
        Column = column;
        Image = image;
    }

    public int Index { get; }
    public int Row { get; }
    public int Column { get; }
    public string Image { get; }

    [ObservableProperty] private bool _isFaceUp;
    [ObservableProperty] private bool _isMatched;
}
