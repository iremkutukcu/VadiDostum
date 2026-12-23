using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

/// <summary>The animals that came to the valley, and the ones still to come.</summary>
public partial class AlbumViewModel : ObservableObject
{
    private readonly GameSession _session;

    public AlbumViewModel(GameSession session)
    {
        _session = session;
    }

    public ObservableCollection<AlbumEntry> Animals { get; } = [];

    [ObservableProperty]
    private string _title = "";

    public void Refresh()
    {
        if (_session.Valley is not { } valley) return;

        Title = $"Komşularım: {valley.Neighbours.Count} / {Catalog.Animals.Count}";
        Animals.Clear();
        foreach (var animal in Catalog.Animals)
        {
            var neighbour = valley.Neighbours.FirstOrDefault(n => n.Code == animal.Code);
            Animals.Add(neighbour is null
                ? new AlbumEntry("Henüz gelmedi", "", animal.HowToMeet, animal.Image, false, [])
                : new AlbumEntry(animal.Nickname, animal.Personality, animal.Fact, animal.Image, true,
                    HeartsFor(neighbour.Friendship)));
        }
    }

    /// <summary>Five heart pictures: full ones for the friendship, empty ones for the rest.</summary>
    private static List<string> HeartsFor(int friendship) =>
        Enumerable.Range(1, Neighbour.BestFriendship)
            .Select(i => i <= friendship ? "heart_full.png" : "heart_empty.png").ToList();
}

public record AlbumEntry(string Title, string Personality, string Text, string Image, bool HasCome, List<string> Hearts);
