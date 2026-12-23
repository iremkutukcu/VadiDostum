using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

/// <summary>The part that is the same for all three games: score, time, result and leaving.</summary>
public abstract partial class MiniGameViewModel : ObservableObject
{
    private readonly GameSession _session;
    private readonly MiniGame _game;

    protected MiniGameViewModel(GameSession session, Func<int, MiniGame> createGame, GameKind kind)
    {
        _session = session;
        _game = createGame(session.Valley?.LevelOf(kind) ?? 1);
        Title = _game.Title;
        PetLook = session.Valley?.Pet.Look;
    }

    protected MiniGame Game => _game;

    public string Title { get; }

    [ObservableProperty] private PetLook? _petLook;
    [ObservableProperty] private string _progressText = "";
    [ObservableProperty] private string _limitText = "";
    [ObservableProperty] private double _limitLeft = 1;
    [ObservableProperty] private string _message = "";
    [ObservableProperty] private bool _isComboOn;
    [ObservableProperty] private bool _isOver;
    [ObservableProperty] private string _resultTitle = "";
    [ObservableProperty] private string _resultText = "";

    /// <summary>The timer of the page calls this 25 times a second.</summary>
    public Task TickAsync()
    {
        if (IsOver) return Task.CompletedTask;
        _game.Tick();
        return UpdateAsync();
    }

    /// <summary>Shows the board of the game. Each game has its own board.</summary>
    protected abstract void ShowBoard();

    protected void ShowStatus()
    {
        ProgressText = _game.ProgressText;
        LimitText = _game.LimitText;
        LimitLeft = _game.LimitLeft;
        Message = _game.Message;
        IsComboOn = _game.IsComboOn;
        ShowBoard();
    }

    /// <summary>Call this after every tick and every move.</summary>
    protected async Task UpdateAsync()
    {
        ShowStatus();
        if (!_game.IsOver || IsOver || _session.Valley is not { } valley) return;

        IsOver = true;
        ResultTitle = _game.IsWon ? "Kazandın!" : "Bu sefer olmadı";
        ResultText = valley.FinishGame(_game.Kind, _game.IsWon);
        PetLook = valley.Pet.Look;
        _session.Message = ResultText;

        try
        {
            await _session.SaveAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ResultText += " Sonuç kaydedilemedi, sonraki hamlede yeniden denenecek.";
        }
    }

    [RelayCommand]
    private Task GiveUpAsync()
    {
        _game.GiveUp();
        return UpdateAsync();
    }

    [RelayCommand]
    private Task CloseAsync() => Shell.Current.GoToAsync("..");
}
