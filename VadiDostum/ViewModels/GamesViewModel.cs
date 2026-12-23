using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

/// <summary>The list of the three mini games.</summary>
public partial class GamesViewModel : ObservableObject
{
    private readonly GameSession _session;

    public GamesViewModel(GameSession session)
    {
        _session = session;
    }

    public ObservableCollection<GameCard> Games { get; } = [];

    [ObservableProperty]
    private string _energyText = "";

    [ObservableProperty]
    private string _message = "";

    public void Refresh()
    {
        if (_session.Valley is not { } valley) return;

        EnergyText = $"Enerji {valley.Pet.Energy} / {Pet.MaxStat}";
        Message = valley.CanPlay ? "" : "Karakterin yorgun. Onu besle ya da günü bitirip dinlendir.";

        Games.Clear();
        AddGame(valley, GameKind.River, "Nehir temizliği", Routes.River, "trash_sise.png", "animal_balik.png",
            "Suyla akan çöplere kaçmadan dokun, hayvanlara dokunma. Üst üste toplarsan puanın ikiye katlanır.");
        AddGame(valley, GameKind.Memory, "Doğa hafızası", Routes.Memory, "animal_kelebek.png", "animal_kirpi.png",
            "Kartları çevir, aynı canlıları eşleştir. Hamle sayın sınırlı.");
        AddGame(valley, GameKind.Sort, "Atık bandı", Routes.Sort, "trash_kavanoz.png", "trash_muz.png",
            "Atık bandın sonuna varmadan kutusunu seç. Üç hakkın var, üst üste bilirsen puanın katlanır.");
    }

    private void AddGame(Valley valley, GameKind kind, string title, string route, string image1, string image2, string text)
    {
        string level = $"Seviye {valley.LevelOf(kind)}, ödül {valley.RewardFor(kind)} tohum";
        Games.Add(new GameCard(title, level, text, route, image1, image2));
    }

    [RelayCommand]
    private async Task PlayAsync(GameCard game)
    {
        if (_session.Valley is not { } valley) return;
        if (!valley.TryStartGame())
        {
            Refresh();
            return;
        }

        try
        {
            await _session.SaveAsync();
        }
        catch (Exception ex)
        {
            // The game can still be played. The next action saves again.
            Debug.WriteLine(ex);
        }
        await Shell.Current.GoToAsync(game.Route);
    }
}

public record GameCard(string Title, string LevelText, string Text, string Route, string Image1, string Image2);
